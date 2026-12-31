# PN532 macOS transport checks

Requires .NET 10. Run from the repository root:

```sh
dotnet run --project Tools/Tests/Pn532MacTransport/Pn532MacTransport.csproj
```

This fixture links production macOS transport, IOKit discovery and configuration code, plus the desktop storage path resolver. It checks that macOS runtime data stays outside the signed app while Editor/Windows/Linux paths retain their existing layout. It also checks callout path validation, Windows COM normalization, ambiguity handling and the system-settings location. On macOS it enumerates matching USB metadata without opening readers and uses an OS pseudo-terminal to validate Darwin ioctl buffer passing, including Apple arm64 variadic stack placement and native error propagation. It does not send PN532 commands or establish physical NFC compatibility.
