# PN532 login regression fixture

Requires .NET 10. Run from the repository root:

```sh
dotnet run --project Tools/Tests/Pn532Login/Pn532Login.csproj
```

The fixture links the production login manager, publisher and protocol driver. Narrow Unity, network and serial doubles exercise refresh, endpoint changes, late requests, scene teardown, cancelled account/avatar/settings work, Type 4 NDEF exchanges, lease expiry and one-reader ownership. It does not establish Unity rendering, device input, phone NFC delivery or server login acceptance. Outputs stay below ignored `Temp/Pn532Login`.
