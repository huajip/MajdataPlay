#nullable enable
using System.Runtime.InteropServices;
using MajdataPlay.Scenes.Login;

var passed = 0;
void Check(bool result, string name)
{
    if (!result) throw new Exception(name);
    Console.WriteLine("PASS " + name);
    passed++;
}
var portableRoot = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "MajplayPortable"));
Check(MajdataPlay.DesktopStorageLayout.ResolveRootPath(Path.Combine(portableRoot, "MajdataPlay.app", "Contents"), true) == portableRoot,
    "macOS player runtime data stays outside the signed app bundle");
Check(MajdataPlay.DesktopStorageLayout.ResolveRootPath(Path.Combine(portableRoot, "Game_Data"), false) == portableRoot,
    "Windows and Linux player data roots remain the installation directory");
Check(MajdataPlay.DesktopStorageLayout.ResolveRootPath(Path.Combine(portableRoot, "Assets"), false) == portableRoot,
    "Unity Editor data root remains the project directory");
Check(Pn532MacCdc.IsPortName("/dev/cu.usbmodemHinata123"), "Darwin USB CDC callout path accepted");
Check(Pn532MacCdc.IsPortName("/dev/cu.usbserial-PN532"), "explicit USB serial PN532 accepted");
foreach (var invalid in new[] { "/dev/cu.Bluetooth-Incoming-Port", "/dev/cu.debug-console", "/dev/tty.usbmodem1", "/dev/cu.usbmodem/../../etc/passwd", "/dev/cu.usbmodem1\n", "COM1" })
{
    Check(!Pn532MacCdc.IsPortName(invalid), "reject non-CDC or unsafe path " + invalid.Replace("\n", "\\n"));
}
Check(Pn532NfcConfiguration.ResolvePort(" /dev/cu.usbmodemHiNaTa ", Array.Empty<string>()) == "/dev/cu.usbmodemHiNaTa", "Mac path case preserved");
Check(Pn532NfcConfiguration.ResolvePort("com12", Array.Empty<string>()) == "COM12", "existing COM normalization preserved");
Check(Pn532NfcConfiguration.ResolvePort("", new[] { "/dev/cu.usbmodemA", "/dev/cu.usbmodemB" }) == null, "multiple readers remain ambiguous");
Check(Pn532NfcConfiguration.ResolvePort("", new[] { "/dev/cu.usbmodemA" }) == "/dev/cu.usbmodemA", "one detected Mac reader accepted");
Check(Pn532NfcConfiguration.Load().Options.Enabled, "new SystemSettings NFC location loads");
if (Pn532MacCdc.IsSupported)
{
    var ports = Pn532CdcDiscovery.PresentHinataPorts();
    Check(ports.All(Pn532MacCdc.IsPortName), "native IOKit enumeration yields only CDC paths");
    Console.WriteLine("Detected Hinata CDC count: " + ports.Length);
    Check(NativeTerminal.openpty(out var master, out var slave, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero) == 0,
        "native Darwin pseudo-terminal created");
    try
    {
        var discipline = -1;
        Check(Pn532MacCdc.ControlBits(slave, 0x4004741a, ref discipline) == 0 && discipline == 0,
            "ioctl integer buffer follows Darwin arm64 variadic stack ABI");
        var invalid = -1;
        Check(Pn532MacCdc.ControlBits(-1, 0x4004741a, ref invalid) == -1 && Marshal.GetLastWin32Error() == 9,
            "ioctl error preserves EBADF");
    }
    finally
    {
        NativeTerminal.close(slave);
        NativeTerminal.close(master);
    }
    var cancelled = new CancellationToken(true);
    try
    {
        using var unused = new Pn532MacCdc("/dev/cu.usbmodemDefinitelyAbsent", cancelled);
        throw new Exception("cancelled constructor should not open a device");
    }
    catch (OperationCanceledException)
    {
        Check(true, "pre-cancelled open exits before touching device");
    }
}
Console.WriteLine($"Passed {passed} transport/discovery checks. Real PN532 hardware exchange not tested.");

namespace MajdataPlay.Scenes.Login
{
    public interface IPn532Port : IDisposable
    {
        void SetDtr(bool enabled);
        void ClearReceived();
        void Write(byte[] bytes);
        int Read(byte[] bytes);
    }
}
namespace MajdataPlay
{
    internal static class MajEnv
    {
        internal static SettingsStub SystemSettings { get; } = new();
    }
    internal sealed class SettingsStub
    {
        internal Pn532NfcOptions NFC { get; } = new();
    }
}

/// <summary>Darwin terminal functions used only for the native ABI regression.</summary>
internal static class NativeTerminal
{
    /// <summary>Creates a pseudo-terminal pair without touching physical serial devices.</summary>
    [DllImport("/usr/lib/libSystem.B.dylib")]
    internal static extern int openpty(out int master, out int slave, IntPtr name, IntPtr termios, IntPtr windowSize);
    /// <summary>Closes one test-owned terminal descriptor.</summary>
    [DllImport("/usr/lib/libSystem.B.dylib")]
    internal static extern int close(int descriptor);
}
