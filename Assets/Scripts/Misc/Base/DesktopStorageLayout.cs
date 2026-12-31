#nullable enable
using System.IO;

namespace MajdataPlay
{
    /// <summary>Resolves writable desktop data outside a macOS application bundle.</summary>
    internal static class DesktopStorageLayout
    {
        /// <summary>Resolves the portable installation directory for desktop runtime data.</summary>
        /// <param name="dataPath">Unity's application data directory, or the project's Assets directory in the Editor.</param>
        /// <param name="isMacPlayer">Whether the directory is the Contents directory of a macOS player bundle.</param>
        /// <returns>The absolute directory containing the player bundle, or the usual parent for other desktop paths.</returns>
        /// <exception cref="System.ArgumentException">The application data path is invalid.</exception>
        /// <exception cref="System.ArgumentNullException">The application data path is null.</exception>
        /// <exception cref="PathTooLongException">The resolved path exceeds the platform limit.</exception>
        public static string ResolveRootPath(string dataPath, bool isMacPlayer)
        {
            return Path.GetFullPath(isMacPlayer
                ? Path.Combine(dataPath, "..", "..")
                : Path.Combine(dataPath, ".."));
        }
    }
}
