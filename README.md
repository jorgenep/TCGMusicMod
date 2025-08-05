# TCG Music Mod

A BepInEx mod that allows you to replace the background music in TCG (Trading Card Game) with your own custom music files.

## Features

- Replace in-game background music with custom tracks
- Supports MP3, WAV, and OGG audio formats
- Automatic random playlist functionality
- Seamless integration with game's audio system
- Volume syncing with game's music settings
- Mutes original game music when custom music is playing

## Installation

### Prerequisites
- BepInEx must be installed in your TCG game directory
- .NET Framework 4.7.2 or higher

### Quick Install (Using Pre-built DLL)
1. Download the latest `TCGMusicMod.dll` from the [Releases](../../releases) page
2. Copy `TCGMusicMod.dll` to your `BepInEx/plugins/` folder
3. Create a folder named `TCGMusic` in the same directory as `TCGMusicMod.dll`
4. Add your music files (MP3, WAV, or OGG) to the `TCGMusic` folder
5. Launch the game

### Manual Build and Install
1. Clone this repository
2. Build the project (see Building section below)
3. Follow steps 2-5 from Quick Install above

## How to Use

1. **Add Music Files**: Place your music files in the `TCGMusic` folder located in the same directory as the mod DLL
   - Supported formats: `.mp3`, `.wav`, `.ogg`
   - Files can have any name
   - The mod will randomly select and play tracks

2. **Launch the Game**: Start your TCG game normally
   - The mod will automatically initialize when you reach the Title screen
   - Custom music will start playing when you enter the Start, MainMenu, or Menu scenes
   - Original game music will be muted during custom music playback

3. **Volume Control**: The mod automatically syncs with the game's music volume settings
   - Adjust music volume through the game's normal audio settings
   - The custom music volume will update in real-time

## File Structure
```
BepInEx/plugins/
├── TCGMusicMod.dll
└── TCGMusic/
    ├── your_song1.mp3
    ├── your_song2.wav
    └── your_song3.ogg
```

## Building from Source

### Prerequisites
- .NET Framework 4.7.2 SDK
- Visual Studio 2019/2022 or Visual Studio Code with C# extension
- Git

### Build Steps
1. **Clone the repository**:
   ```bash
   git clone https://github.com/jorgenep/TCGMusicMod.git
   cd TCGMusicMod
   ```

2. **Set up references**: Ensure the following DLL files are in the `references/` folder:
   - `0Harmony.dll` (from BepInEx)
   - `Assembly-CSharp.dll` (from TCG game)
   - `BepInEx.dll` (from BepInEx)
   - `UnityEngine.dll` (from TCG game)
   - `UnityEngine.AudioModule.dll` (from TCG game)
   - `UnityEngine.CoreModule.dll` (from TCG game)
   - `UnityEngine.UnityWebRequestAudioModule.dll` (from TCG game)
   - `UnityEngine.UnityWebRequestModule.dll` (from TCG game)

3. **Build the project**:
   ```bash
   dotnet build --configuration Release
   ```

4. **Locate the output**: The compiled `TCGMusicMod.dll` will be in `bin/Release/net472/`

### Finding Game DLLs
The required Unity and game DLLs can typically be found in:
- `[Game Directory]/[Game]_Data/Managed/` (Unity DLLs and Assembly-CSharp.dll)
- `[Game Directory]/BepInEx/core/` (BepInEx and Harmony DLLs)

## Troubleshooting

### No Music Playing
- Check that music files are in the correct `TCGMusic` folder
- Verify file formats are supported (MP3, WAV, OGG)
- Check BepInEx console/log for error messages
- Ensure the mod is loaded by BepInEx (check plugins folder)

### Music Not Stopping Original Tracks
- Verify you're in a supported scene (Start, MainMenu, or Menu)
- Check BepInEx logs for any Harmony patching errors

### Build Errors
- Ensure all reference DLLs are present and correct versions
- Verify .NET Framework 4.7.2 is installed
- Check that file paths don't contain special characters

### Log Files
Check the BepInEx console window or log file for detailed information:
- Console: Press F12 in-game (if BepInEx console is enabled)
- Log file: `BepInEx/LogOutput.log`

## Technical Details

- **Plugin ID**: `com.kori144.tcgmusicmod`
- **Version**: 1.0.1
- **Compatible Scenes**: Title (initialization), Start, MainMenu, Menu
- **Audio System**: Uses Unity's AudioSource with UnityWebRequest for file loading
- **Framework**: BepInEx with Harmony patching

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## License

This project is open source. Please respect the original game's terms of service when using this mod.

## Changelog

### v1.0.1
- Initial release
- Basic music replacement functionality
- Support for MP3, WAV, and OGG formats
- Automatic volume syncing
- Random playlist feature
