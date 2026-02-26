# Archive Extractor - Copilot Instructions

## Project Overview
This is a modern C# WinUI 3 application for handling multiple archive formats on Windows. When an archive file is opened, it displays a beautiful modern window with two buttons: "Extragere" (Extract) and "Deschidere" (Open).

## Technology Stack
- WinUI 3 for modern Windows UI
- .NET 8.0 targeting Windows 10/11
- XAML for UI design
- C# for business logic

## Supported Formats
- ZIP (full extraction automation using .NET built-in ZipFile)
- RAR, 7Z, TAR, GZ, BZ2, XZ, CAB, ISO, ACE, ARJ (recognized, can be opened with default Windows application)

## Project Structure
- `ZipExtractor.csproj` - C# project file targeting .NET 8.0 with WinUI 3
- `App.xaml` / `App.xaml.cs` - WinUI 3 application entry point  
- `MainWindow.xaml` / `MainWindow.xaml.cs` - Main window with modern UI and archive handling logic
- `app.manifest` - Application manifest for Windows compatibility
- `Assets/` - Application assets and icons
- `README.md` - Project documentation with installation and usage instructions

## Key Features
- Modern WinUI 3 interface with native Windows styling
- "Deschidere": Opens archive file with Windows default application (works for all formats)
- "Extragere": Fully automated extraction for ZIP files; helpful message for other formats
- Command line argument support for any archive file path
- Multi-format recognition with user-friendly format names
- Modern progress visualization during ZIP extraction
- Error handling with elegant dialog boxes
- Automatic dark/light theme support

## Development Notes
- Requires .NET 8.0 SDK and Windows App SDK for compilation
- Uses System.IO.Compression.ZipFile for ZIP extraction (performance)
- Multi-format recognition without external dependencies
- Designed to be associated with multiple archive file types as default handler
- Romanian language UI text
- Modern WinUI 3 design language

## Dependencies
- .NET 8.0 targeting Windows 10/11
- Microsoft.WindowsAppSDK for WinUI 3 support
- Microsoft.Windows.SDK.BuildTools for Windows-specific APIs

## Build Instructions
1. Install .NET 8.0 SDK
2. Install Windows App SDK (included in Visual Studio 2022)
3. Run `dotnet build` to compile
4. Run `dotnet run -- "filepath.zip"` to test ZIP extraction
5. Run `dotnet run -- "filepath.rar"` to test format recognition
3. Run `dotnet run -- "filepath.zip"` to test
4. Run `dotnet run -- "filepath.rar"` to test RAR files
5. Run `dotnet run -- "filepath.7z"` to test 7Z files