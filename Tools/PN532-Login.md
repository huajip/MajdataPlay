# PN532 tap-to-login

Tap a compatible reader with your phone to open the current login QR URL,
then complete the normal web authorization. MajdataPlay controls the reader
directly; no bridge or launcher script is needed.

## Setup

With the game closed, merge this section into the existing `system-settings.json`:

```json
{
  "NFC": {
    "Enabled": true,
    "Port": "",
    "Diagnostics": true
  }
}
```

These are the defaults, including when `NFC` is absent. An empty `Port` selects
one connected Hinata Lite CDC interface; other compatible PN532 readers or
multiple devices need an explicit port, such as `"COM1"` on Windows or `"/dev/cu.usbmodemHinata123"` on macOS. No unrelated ports
are probed. Set `Enabled` to `false` to disable NFC. The settings are saved with
the game but hidden from its settings UI; restart after editing.

`MAJ_PN532_NFC` (`1`/`true` or `0`/`false`) and `MAJ_PN532_PORT` are optional
JSON overrides. `MAJ_PN532_AUTH_HOST` is unused in this revision.

## Login and cleanup

Set `Network.Online.Enable` to `true` and keep your servers in
`Network.Online.ApiEndpoints` in `system-settings.json`.
The login scene visits them in order. Each server must support machine
registration and QR authorization; NFC uses that server's displayed HTTP/HTTPS
QR URL unchanged, with no separate server list or host allowlist.

Refresh, server changes, successful login and leaving the login scene stop the
old NFC target. Pending authorization checks renew an eight-second NFC lease;
without a timely pending response, emulation stops. Clearing NFC does not
invalidate a URL already opened or copied on a phone.

QR refresh, cancel, server changes, successful password login and scene teardown
retire the old request and attempt server revocation with a separate ten-second
cleanup deadline. A registration completing after retirement also revokes its
returned ticket. Accepted QR tickets are consumed by the server. Cleanup failure
is logged and server expiry remains the fallback; no client can guarantee
revocation when the server is unreachable.

## Reader requirements

The reader must support PN532 command pass-through and target-mode commands
`TgInitAsTarget`, `TgGetData` and `TgSetData`, along with `SAMConfiguration`,
`RFConfiguration` and `SetParameters`. Not every PN532 reader or firmware
supports this feature; compatible Hinata readers are one example.

Supported transports are Windows CDC/COM and macOS USB CDC callout ports at
115200 baud. macOS discovery reads IOKit USB properties for Hinata Lite
VID `F822`, PID `0148`, without opening unrelated devices. Multiple matching
readers require an explicit port. macOS preserves callout path case and
configures Darwin termios directly; no serial daemon or third-party driver is
installed. Firmware must release target mode when DTR goes low; HID NFC and
Linux transports are not implemented. Emulation temporarily occupies the reader, so ordinary card
reading and other PN532 pass-through clients cannot use it concurrently.
Cleanup releases the port with DTR low; normal card-reading recovery depends
on the firmware and still needs hardware validation.

## Troubleshooting and validation

With `Diagnostics` enabled, `[MajNfc]` logs record events, not URLs or tickets.
Device errors leave QR/web login available.

| Symptom | Check |
| --- | --- |
| No NFC target | Check `Enabled`, the Windows COM or macOS USB callout port and any environment overrides. Close other serial clients. |
| Multiple readers or a different PN532 device | Set its actual port in `NFC.Port`; automatic selection is limited to the matching CDC interface. |
| Device fault or unplug | Reconnect the reader and refresh the QR. Check firmware support for the required commands and DTR cleanup. |
| The QR URL itself is invalid | Check the server's authorization flow. NFC uses the same URL and cannot repair a server ticket. |

Run the protocol and login fixture with .NET 10:

```sh
dotnet run --project Tools/Tests/Pn532Login/Pn532Login.csproj
```

It uses mocked network, Unity and serial dependencies; it does not establish a
complete Unity build or successful phone/reader testing.

Run native macOS discovery, Darwin ABI and configuration checks separately:

```sh
dotnet run --project Tools/Tests/Pn532MacTransport/Pn532MacTransport.csproj
```

The ABI check uses an OS pseudo-terminal, not a PN532. Real reader target mode,
phone NDEF delivery, DTR recovery and end-to-end server authorization still need
the compatible reader and phone. MML input/touch/LED hardware validation is
independent of NFC.

## Store Mac package

Use Unity 6000.3.17f1 to build `StandaloneOSX` with
`-executeMethod MajdataPlay.Editor.CustomBuild.BuildRelease` and
`-macOSArchitecture ARM64`. Install into a new versioned user application
directory. Do not replace an existing installation or service.

For the store disk constraint, exclude bundled
`Contents/Resources/Data/StreamingAssets/MaiCharts` from the staged app and leave
only a small marker in the installation-root `MaiCharts` directory. The marker prevents
the desktop resource checker from attempting to restore bundled charts into an
empty directory. Keep `system-settings.json`, `Cache`, `Runtime`, `Logs`,
`MaiCharts` and `Skins` next to the `.app`, outside its signed contents. Existing
Mac installations with these files inside the app are left untouched; copy only
their intended configuration manually when migrating. Never transfer an existing chart library, chart media, caches,
databases or account credentials. Keep online networking disabled until the
intended server is configured; chart content is not preloaded.

The default DAO HID mapping uses VID `0E8F`, PID `1224` and the upstream MML
input/touch/LED implementation. Set `IO.Manufacturer` to `Dao` for that mapping,
with button ring, touch panel and LED output enabled. Existing generic/MML
firmware using another VID/PID needs its actual matching HID configuration.
macOS device detection and the game startup log must be checked on the target;
a build alone does not validate input or lighting.
