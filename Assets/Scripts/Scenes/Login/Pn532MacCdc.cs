#nullable enable
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace MajdataPlay.Scenes.Login
{
    /// <summary>Darwin CDC transport; one worker owns a nonblocking descriptor.</summary>
    internal sealed class Pn532MacCdc : IPn532Port
    {
        private const string LibC = "/usr/lib/libSystem.B.dylib";
        private readonly CancellationToken _stop;
        private readonly byte[] _original = new byte[72];
        private int _fd = -1;
        private bool _saved;

        /// <summary>Whether this process uses Darwin, including Mono's Unix platform value.</summary>
        internal static bool IsSupported => RuntimeInformation.IsOSPlatform(OSPlatform.OSX);

        /// <summary>Accepts only flat USB callout device names, preserving their case.</summary>
        internal static bool IsPortName(string? port)
        {
            if (port == null || !(port.StartsWith("/dev/cu.usbmodem", StringComparison.Ordinal) ||
                port.StartsWith("/dev/cu.usbserial", StringComparison.Ordinal)))
            {
                return false;
            }
            foreach (var c in port.Substring(8))
            {
                if (!(char.IsLetterOrDigit(c) || c == '.' || c == '-' || c == '_'))
                {
                    return false;
                }
            }
            return port.Length > 16;
        }

        /// <summary>Opens 115200 8N1 CDC without RTS reset pulses.</summary>
        internal Pn532MacCdc(string port, CancellationToken stop)
        {
            if (!IsSupported || !IsPortName(port))
            {
                throw new ArgumentException("pn532_invalid_mac_cdc_port");
            }
            _stop = stop;
            stop.ThrowIfCancellationRequested();
            try
            {
                _fd = open(port, 2 | 4 | 0x20000); // O_RDWR | O_NONBLOCK | O_NOCTTY
                if (_fd < 0 || ioctl(_fd, 0x2000740d, IntPtr.Zero) < 0) // TIOCEXCL
                {
                    throw new IOException("pn532_cdc_open_failed");
                }
                // Darwin arm64/x64 termios: four 64-bit flags, 20 control bytes,
                // four padding bytes, then two 64-bit baud values: 72 bytes.
                if (tcgetattr(_fd, _original) != 0)
                {
                    throw new IOException("pn532_cdc_get_state_failed");
                }
                _saved = true;
                var raw = (byte[])_original.Clone();
                cfmakeraw(raw);
                var flags = BitConverter.ToUInt64(raw, 16);
                flags = (flags & ~0x00030000UL) | 0x00008B00UL; // no RTS/CTS, CLOCAL | CREAD | CS8
                Array.Copy(BitConverter.GetBytes(flags), 0, raw, 16, 8);
                raw[48] = 0; // VMIN
                raw[49] = 0; // VTIME; poll owns deadlines
                if (cfsetspeed(raw, 115200) != 0 || tcsetattr(_fd, 0, raw) != 0)
                {
                    throw new IOException("pn532_cdc_configure_failed");
                }
                stop.ThrowIfCancellationRequested();
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        /// <summary>Checks cancellation and descriptor lifetime.</summary>
        private void Check()
        {
            _stop.ThrowIfCancellationRequested();
            if (_fd < 0)
            {
                throw new ObjectDisposedException(nameof(Pn532MacCdc));
            }
        }

        /// <summary>Waits a bounded interval for descriptor readiness.</summary>
        private bool Ready(short events, int milliseconds)
        {
            var descriptor = new PollDescriptor { Descriptor = _fd, Events = events };
            var result = poll(ref descriptor, 1, milliseconds);
            Check();
            if (result < 0 && Marshal.GetLastWin32Error() == 4)
            {
                return false; // EINTR
            }
            if (result < 0 || (descriptor.ReturnedEvents & 0x38) != 0)
            {
                throw new IOException("pn532_cdc_disconnected");
            }
            return result > 0 && (descriptor.ReturnedEvents & events) != 0;
        }

        /// <inheritdoc/>
        public void SetDtr(bool enabled)
        {
            Check();
            var bit = 2; // TIOCM_DTR
            if (ControlBits(_fd, enabled ? 0x8004746cUL : 0x8004746bUL, ref bit) < 0)
            {
                throw new IOException("pn532_cdc_dtr_failed");
            }
        }

        /// <inheritdoc/>
        public void ClearReceived()
        {
            Check();
            if (tcflush(_fd, 1) != 0) // TCIFLUSH
            {
                throw new IOException("pn532_cdc_clear_failed");
            }
        }

        /// <inheritdoc/>
        public int Read(byte[] buffer)
        {
            Check();
            if (!Ready(1, 10))
            {
                return 0;
            }
            var count = read(_fd, buffer, (UIntPtr)buffer.Length).ToInt64();
            if (count < 0 && (Marshal.GetLastWin32Error() == 35 || Marshal.GetLastWin32Error() == 4))
            {
                return 0;
            }
            if (count < 0 || count > buffer.Length)
            {
                throw new IOException("pn532_cdc_read_failed");
            }
            return (int)count;
        }

        /// <inheritdoc/>
        public void Write(byte[] bytes)
        {
            Check();
            if (bytes.Length == 0)
            {
                return;
            }
            if (!Ready(4, 100) || write(_fd, bytes, (UIntPtr)bytes.Length).ToInt64() != bytes.Length)
            {
                // Do not retry the suffix of a partially delivered protocol frame.
                throw new IOException("pn532_cdc_write_failed");
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            var descriptor = Interlocked.Exchange(ref _fd, -1);
            if (descriptor < 0)
            {
                return;
            }
            try
            {
                if (_saved)
                {
                    tcsetattr(descriptor, 0, _original);
                }
                var bit = 2;
                ControlBits(descriptor, 0x8004746bUL, ref bit);
            }
            finally
            {
                close(descriptor);
            }
        }

        /// <summary>Calls Darwin's variadic ioctl with the argument on the arm64 stack.</summary>
        /// <param name="descriptor">The open serial or terminal descriptor.</param>
        /// <param name="request">The ioctl request containing the integer buffer size.</param>
        /// <param name="value">The integer buffer read or written by the kernel.</param>
        /// <returns>The native result; a negative value sets the last native error.</returns>
        internal static int ControlBits(int descriptor, ulong request, ref int value)
        {
            // Apple arm64 passes variadic arguments on the stack. Six unused
            // integer slots fill x2-x7 so the third C argument lands there.
            if (RuntimeInformation.ProcessArchitecture == Architecture.Arm64)
            {
                return ioctlArm64(descriptor, request, IntPtr.Zero, IntPtr.Zero,
                    IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, ref value);
            }
            return ioctlBits(descriptor, request, ref value);
        }

        /// <summary>Darwin's eight-byte pollfd ABI.</summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct PollDescriptor
        {
            internal int Descriptor;
            internal short Events;
            internal short ReturnedEvents;
        }
        [DllImport(LibC, SetLastError = true)] private static extern int open(string path, int flags);
        [DllImport(LibC)] private static extern int close(int descriptor);
        [DllImport(LibC, SetLastError = true)] private static extern int ioctl(int descriptor, ulong request, IntPtr value);
        /// <summary>Apple arm64 variadic ioctl entry, with its integer pointer on the stack.</summary>
        [DllImport(LibC, EntryPoint = "ioctl", SetLastError = true)]
        private static extern int ioctlArm64(int descriptor, ulong request, IntPtr x2, IntPtr x3,
            IntPtr x4, IntPtr x5, IntPtr x6, IntPtr x7, ref int value);
        [DllImport(LibC, EntryPoint = "ioctl", SetLastError = true)] private static extern int ioctlBits(int descriptor, ulong request, ref int value);
        [DllImport(LibC, SetLastError = true)] private static extern int tcgetattr(int descriptor, [Out] byte[] state);
        [DllImport(LibC, SetLastError = true)] private static extern int tcsetattr(int descriptor, int action, byte[] state);
        [DllImport(LibC)] private static extern void cfmakeraw([In, Out] byte[] state);
        [DllImport(LibC, SetLastError = true)] private static extern int cfsetspeed([In, Out] byte[] state, ulong speed);
        [DllImport(LibC, SetLastError = true)] private static extern int tcflush(int descriptor, int queue);
        [DllImport(LibC, SetLastError = true)] private static extern int poll(ref PollDescriptor descriptor, uint count, int milliseconds);
        [DllImport(LibC, SetLastError = true)] private static extern IntPtr read(int descriptor, [Out] byte[] bytes, UIntPtr count);
        [DllImport(LibC, SetLastError = true)] private static extern IntPtr write(int descriptor, byte[] bytes, UIntPtr count);
    }
}
