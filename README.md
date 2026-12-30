An Archipelago mod for BIOMORPH! It currently covers from the beginning of the game through the end of
the Athenaeum.

## Installation Instructions
These instructions are for the Windows Steam version of the game. I haven't tested compatibility with other versions.
1. Get [MelonLoader](https://github.com/LavaGang/MelonLoader.Installer), and follow the instructions to install it in your copy of BIOMORPH.
2. From this repository's releases page, download `BiomorphRandomizer.dll` and `Archipelago.MultiClient.Net.dll` and copy them both into the `Mods` folder in the game files.
3. Open the game. If it's the first time after installing MelonLoader, it may take some time to open.

## Usage
On the main menu, choose the Archipelago button. Then input the host and port you want to connect to (for example, the host might be archipelago.gg and the port might be 44862). Input the password if there is one, or leave the password blank otherwise. Finally, input the name of your player slot, and click Start Game.

The game will load your three randomizer save files, which are separate from your normal saves. When you choose a save file (or new game) to start, the game will attempt to connect to the Archipelago multiworld. If it can't, it will try again periodically during gameplay. Once the game connects, you will see what randomized items you find and receive, but if you want to use Archipelago commands like `!hint`, you'll need to use a text client.

If you want to play a normal, non-randomized save, choose Start Game from the main menu instead of from the Archipelago panel.

The current goal is to finish the Athenaeum and obtain the map key.

## Preferences
As long as you've opened the game once with the mod installed, you can go to UserData/MelonPreferences.cfg and find the following options under `[biomorph_randomizer_options]`:

enable: If this is false, the mod won't apply its patches, meaning the Archipelago menu won't appear and the game will behave normally. Defaults to true.

hide_port: If this is true, the port will appear as ***** when you type it in. Defaults to false.

To modify these options, edit the file and save it before opening the game.