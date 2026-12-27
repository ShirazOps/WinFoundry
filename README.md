# WinFoundry

WinFoundry is a WinUI 3 desktop application for managing local AI models through
Microsoft Foundry Local, with room to add WinML as a separate backend.

## Current capabilities

- Browse the Foundry Local model catalogue for the device.
- Download models and view download progress.
- Load, unload, and remove cached models.

The app targets .NET 11 and Windows 11, version 24H2 (build 26100) or later.

## Development

Build the application from the repository root:

```powershell
dotnet build .\src\WinFoundry\WinFoundry.csproj --configuration Release
```

To run the packaged app during development, use the WinApp CLI:

```powershell
winapp run .\src\WinFoundry\WinFoundry.csproj
```

Refresh the catalogue from the Foundry Local page to connect to the Foundry
Local SDK. Model downloads are started explicitly by the user.

## Microsoft Store package

The `Store package` GitHub Actions workflow builds unsigned x64 and ARM64
packages and uploads the `.msixupload` file as the `winfoundry-store-upload`
workflow artifact. It does not sign or publish the app.

Before submitting the artifact, replace the package `Identity` name and
publisher, and `PublisherDisplayName`, in
`src/WinFoundry/Package.appxmanifest` with the exact values assigned in Partner
Center. The current values are generated placeholders.
