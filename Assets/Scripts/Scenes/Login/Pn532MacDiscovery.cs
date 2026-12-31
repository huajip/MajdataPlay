#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace MajdataPlay.Scenes.Login
{
    /// <summary>Read-only IOKit discovery of the Hinata USB CDC interface.</summary>
    internal static class Pn532MacDiscovery
    {
        private const string IOKit = "/System/Library/Frameworks/IOKit.framework/IOKit";
        private const string CoreFoundation = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation";
        private const uint Utf8 = 0x08000100;

        /// <summary>Returns known USB device callout ports without opening them.</summary>
        internal static string[] PresentHinataPorts()
        {
            if (!Pn532MacCdc.IsSupported)
            {
                return Array.Empty<string>();
            }
            var ports = new HashSet<string>(StringComparer.Ordinal);
            // IOServiceGetMatchingServices consumes the matching dictionary.
            var matching = IOServiceMatching("IOSerialBSDClient");
            if (matching == IntPtr.Zero || IOServiceGetMatchingServices(0, matching, out var iterator) != 0)
            {
                return Array.Empty<string>();
            }
            try
            {
                uint service;
                while ((service = IOIteratorNext(iterator)) != 0)
                {
                    try
                    {
                        if (ReadNumber(service, "idVendor") != 0xF822 || ReadNumber(service, "idProduct") != 0x0148)
                        {
                            continue;
                        }
                        var path = ReadString(service, "IOCalloutDevice");
                        if (Pn532MacCdc.IsPortName(path))
                        {
                            ports.Add(path!);
                        }
                    }
                    finally
                    {
                        IOObjectRelease(service);
                    }
                }
            }
            finally
            {
                IOObjectRelease(iterator);
            }
            var result = new string[ports.Count];
            ports.CopyTo(result);
            Array.Sort(result, StringComparer.Ordinal);
            return result;
        }

        /// <summary>Searches a service and its parents, never siblings, for USB properties.</summary>
        private static IntPtr Property(uint service, string name)
        {
            var key = CFStringCreateWithCString(IntPtr.Zero, name, Utf8);
            if (key == IntPtr.Zero)
            {
                return IntPtr.Zero;
            }
            try
            {
                return IORegistryEntrySearchCFProperty(service, "IOService", key, IntPtr.Zero, 3);
            }
            finally
            {
                CFRelease(key);
            }
        }

        /// <summary>Reads a numeric property, returning -1 when absent or differently typed.</summary>
        private static int ReadNumber(uint service, string name)
        {
            var value = Property(service, name);
            if (value == IntPtr.Zero)
            {
                return -1;
            }
            try
            {
                return CFGetTypeID(value) == CFNumberGetTypeID() && CFNumberGetValue(value, 3, out var number) ? number : -1;
            }
            finally
            {
                CFRelease(value);
            }
        }

        /// <summary>Reads a bounded UTF-8 callout device path.</summary>
        private static string? ReadString(uint service, string name)
        {
            var value = Property(service, name);
            if (value == IntPtr.Zero)
            {
                return null;
            }
            try
            {
                var text = new StringBuilder(1024);
                return CFGetTypeID(value) == CFStringGetTypeID() && CFStringGetCString(value, text, 1024, Utf8) ? text.ToString() : null;
            }
            finally
            {
                CFRelease(value);
            }
        }

        [DllImport(IOKit)] private static extern IntPtr IOServiceMatching(string name);
        [DllImport(IOKit)] private static extern int IOServiceGetMatchingServices(uint port, IntPtr matching, out uint iterator);
        [DllImport(IOKit)] private static extern uint IOIteratorNext(uint iterator);
        [DllImport(IOKit)] private static extern int IOObjectRelease(uint value);
        [DllImport(IOKit)] private static extern IntPtr IORegistryEntrySearchCFProperty(uint entry, string plane, IntPtr key, IntPtr allocator, uint options);
        [DllImport(CoreFoundation)] private static extern IntPtr CFStringCreateWithCString(IntPtr allocator, string text, uint encoding);
        [DllImport(CoreFoundation)] private static extern void CFRelease(IntPtr value);
        [DllImport(CoreFoundation)] private static extern UIntPtr CFGetTypeID(IntPtr value);
        [DllImport(CoreFoundation)] private static extern UIntPtr CFNumberGetTypeID();
        [DllImport(CoreFoundation)] private static extern UIntPtr CFStringGetTypeID();
        [DllImport(CoreFoundation)] [return: MarshalAs(UnmanagedType.I1)] private static extern bool CFNumberGetValue(IntPtr value, int type, out int number);
        [DllImport(CoreFoundation)] [return: MarshalAs(UnmanagedType.I1)] private static extern bool CFStringGetCString(IntPtr value, StringBuilder text, long size, uint encoding);
    }
}
