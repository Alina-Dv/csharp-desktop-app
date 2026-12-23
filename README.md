# Artichaut Hotel – desktop app (Avalonia, MVVM)

## Run
Start the API (http://localhost:8080), then:

    dotnet run --project ApiArtichaut.AvaloniaApplication

Without the API: set `"UseFakeData": true` in `appsettings.json` (any email and password).

## Settings (appsettings.json, next to the program)
- `ApiBaseUrl`: server address. On hotel computers use the server's address, preferably https
  (with http, passwords travel unencrypted on the network).
- `StaffOnly`: refuses accounts that have a guest profile.

## Structure (MVVM)
- `Views/` screens (XAML only) · `ViewModels/` screen logic and commands · `Models/` data shown on screen
- `Dtos/` JSON exchanged with the API (same as the console app)
- `Services/` console app services; `ApiHotelService` turns DTOs into models

## Known limits (no API call for these in the console app)
- Check-in / check-out are saved on this computer only
  (`%LOCALAPPDATA%\Artichaut\stays.json` or `~/.local/share/Artichaut/stays.json`).
- Client names come from `GET guests` if the API has it (assumed: id, firstName, lastName).
  Otherwise "Guest #id" is shown, except for bookings created on this computer.

## Build the installers (.NET 11 SDK needed only on the build computer)
- Windows: `powershell -ExecutionPolicy Bypass -File packaging\build-windows.ps1` (with Inno Setup 6)
- Linux: `bash packaging/build-linux.sh`, then `sudo apt install ./dist/artichaut_1.0.0_amd64.deb`
