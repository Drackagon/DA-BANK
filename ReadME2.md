# DA-BANK

## Project Description

DA-BANK is a multiplayer, tycoon-style banking game developed using Godot and C#. Players begin with a small banking office where they issue loans to customers and earn money over time. As their balance grows, they can improve their bank to generate more income.

Players can also invest the money they earn to try to increase their wealth. Investments have randomized outcomes, meaning players can earn more money or risk going bankrupt. Throughout the game, players must manage their resources, decide when to upgrade their banks, and choose when to invest.

The objective is to finish the session with the highest balance or survive longer than the opposing team without going bankrupt.

## Project Objectives

- Create a tycoon-style banking game in which players can upgrade their banks over time.
- Allow players to generate income by issuing loans and collecting money over time.
- Implement investments with randomized outcomes and financial risk.
- Encourage strategic decisions involving income, upgrades, and investments.
- Support multiplayer gameplay with two-player and four-player options.
- Establish winning and losing conditions based on financial performance and survival.

## Game Controlls

Left Joystick: Up, Down, Left, Right
X: Sprint
A: Select
Menu Button: Pauses
View Button: Unpauses
D-Pad: Menu Navigation.

## How to Open and Run the Game

1. Install a compatible version of Godot with .NET/C# support.
2. Clone or download the project from the [DA-BANK GitHub repository](https://github.com/Drackagon/DA-BANK).
3. Open the project's `project.godot` file in Godot.
4. Allow Godot to import the project resources and build the C# scripts.
5. Run the project using the Play Project button.
6. The game starts at the main menu, where players can choose between two-player and four-player gameplay.

The project uses an autoloaded `GameManager` node to maintain shared game information, including the selected game mode.

## Project Structure

Directory or file / Purpose

`Assets/`          Graphics, character sprites, buildings, and other game assets.
`Scenes/`          Main menu, player scenes, maps, split-screen scenes, and other game scenes.
`Scripts/`         C# scripts for players, banking, UI, game management, and split-screen functionality.
`project.godot`    Main project configuration, startup scene, autoloads, and input settings.
`DA-Bank.csproj`   C# project configuration.
`README.md`        Project description, team contributions, and testing documentation.

## Where to Find and Test Game Features

### 1. Main Menu

**Files:**

- Scene: `Scenes/main_menu.tscn`
- Two-player selection: `Scripts/TwoPlayer.cs`
- Four-player selection: `Scripts/FourPlayer.cs`

**How to test:**

1. Run the project.
2. Confirm that the DA-BANK title screen appears.
3. Select the two-player option and verify that the corresponding split-screen scene opens.
4. Return to the menu and select the four-player option.
5. Verify that the four-player split-screen scene opens.

The selection scripts set the chosen game mode in the `GameManager` and change scenes.

### 2. Player Movement and Controller Support

**Files:**

- Base player class: `Scripts/players.cs`
- Player 1: `Scripts/Player1.cs`
- Player 2: `Scripts/Player2.cs`
- Player 3: `Scripts/Player3.cs`
- Player 4: `Scripts/Player4.cs`
- Player scenes: `Scenes/Player_1.tscn`, `Scenes/Player_2.tscn`, `Scenes/Player_3.tscn`, and `Scenes/Player_4.tscn`
- Input configuration: `project.godot`

**How to test:**

1. Start a two-player or four-player game.
2. Connect the required controllers.
3. Move each player using the left analog stick.
4. Verify that each controller operates its assigned player.
5. Test the sprint action using the configured sprint input.

Each player class inherits the shared movement and player functionality from the `players` base class and sets its own controller device ID.

### 3. Split-Screen Multiplayer

**Files:**

- Two-player scene: `Scenes/split_screen.tscn`
- Four-player scene: `Scenes/4_player_split_screen.tscn`
- Two-player split-screen logic: `Scripts/SplitScreen.cs`
- Four-player split-screen logic: `Scripts/SplitScreen4P.cs`

**How to test:**

1. Select the required player count from the main menu.
2. Confirm that the game displays the appropriate split-screen layout.
3. Connect the required number of controllers.
4. Verify that the players appear in their intended viewports.
5. Move the players independently and confirm that the split-screen layout remains functional.

The split-screen scripts initialize the viewports and configure their shared 2D world.

### 4. Maps and Levels

**Files:**

- First map: `Scenes/map.tscn`
- Second map: `Scenes/map2.tscn`
- Two-player second-stage scene: `Scenes/2_player_split_screen2.tscn`
- Four-player second-stage scene: `Scenes/4_player_split_screen2.tscn`

**How to test:**

1. Start the game and enter the first level.
2. Explore the playable map and check player movement and collisions.
3. Test the banking areas and monitor changes to the player's balance.
4. Progress through the timed gameplay objective.
5. Verify that the appropriate next-stage scene loads when the configured goal is reached.

The scene-transition logic uses the selected game mode to determine which second-stage scene to load.

### 5. Bank Income and Resource Management

**Files:**

- Player balance and income variables: `Scripts/players.cs`
- First bank: `Scripts/Bank1.cs`
- Second bank: `Scripts/Bank2.cs`
- Player interface: `Scripts/GameUI.cs`, `Scripts/GameUI2.cs`

**How to test:**

1. Start a game and note the player's starting balance.
2. Enter the relevant bank area.
3. Verify that the bank's income settings are applied and that the relevant timer is started.
4. Observe the balance and paycheck-related values as the game progresses.
5. Confirm that the interface displays the player's balance and progress toward the objective.

The player class contains balance, paycheck, and pay-related variables. The bank scripts configure paycheck values and activate the income process.

### 6. Game Timer and Win/Lose Conditions

**Files:**

- First-stage game interface: `Scripts/GameUI.cs`
- Second-stage game interface: `Scripts/GameUI2.cs`
- Player balance: `Scripts/players.cs`

**How to test:**

1. Start a game and observe the balance, progress bar, and countdown timer.
2. For the first stage, verify the configured balance goal of $2,000.
3. For the second stage, verify the configured balance goal of $10,000.
4. Reach the relevant goal and verify the scene-transition behavior.
5. Allow the timer to expire without reaching the goal and verify the game-over transition back to the main menu.

The UI scripts monitor the player's balance against the configured goal and use the remaining timer to determine the next transition.

### 7. Pausing The World

The game includes a pause feature

**How to test:**

1. Begin a game and open the pause menu using the configured pause input.
2. Verify that gameplay pauses.
3. Resume the game.
4. Confirm that normal gameplay continues.

**Scene/script location:** Add the exact path of the pause-menu scene or script from the current project before submitting.

### 8. Sound and Visual Assets

**Files:**

- Sound scene: `Scenes/Sounds.tscn`
- Asset directory: `Assets/`

**How to test:**

1. Run the game.
2. Check that the character sprites, buildings, map graphics, and interface elements appear correctly.
3. Test the relevant gameplay scenes and verify that their configured sound effects play.

## Object-Oriented Programming Concepts

### Inheritance

**Files:** `Scripts/players.cs`, `Scripts/Player1.cs`, `Scripts/Player2.cs`, `Scripts/Player3.cs`, and `Scripts/Player4.cs`.

The four player classes inherit from the shared `players` class. This allows them to reuse player movement, balance, animation, and other common functionality while configuring their individual controller device IDs.

### Encapsulation

Examples of private members can be found in several scripts:

- `Scripts/players.cs` contains the private `_animatedSprite` variable.
- `Scripts/TwoPlayer.cs` and `Scripts/FourPlayer.cs` contain private `ButtonPressed()` methods.
- `Scripts/SplitScreen.cs` and `Scripts/SplitScreen4P.cs` contain private viewport variables.

These members keep implementation details within the classes that use them.

### Type Checking with `is`

**Files:** `Scripts/Bank1.cs` and `Scripts/Bank2.cs`.

The bank scripts use the C# `is` operator to check whether a node entering the bank area is a player of type `players` before executing player-specific behavior.

### Enumeration

**File:** `Scripts/GameManager.cs`.

The `GameMode` enum defines `TwoPlayer` and `FourPlayer`. The selected value determines which game mode and corresponding scene the game uses.

### Abstract Classes and Generic Instantiation

The abstract-class requirement and a verified example of `PackedScene.Instantiate<T>()` still need to be documented using the exact code location once those implementations are present in the project version being submitted.

## Godot Features

### `_Ready()`

The `_Ready()` lifecycle method is used in scripts including:

- `Scripts/players.cs`
- `Scripts/GameManager.cs`
- `Scripts/TwoPlayer.cs`
- `Scripts/FourPlayer.cs`
- `Scripts/SplitScreen.cs`
- `Scripts/SplitScreen4P.cs`

These methods initialize references, configure player devices, set up the user interface, and initialize split-screen viewports when nodes enter the scene tree.

### Input Map

**File:** `project.godot`

The project configures controller-related input actions for the players, along with menu acceptance and sprint actions.

To test the inputs, open the project in Godot and inspect **Project → Project Settings → Input Map**.

### Scene Changes

Scene changes are implemented in:

- `Scripts/TwoPlayer.cs`
- `Scripts/FourPlayer.cs`
- `Scripts/GameUI.cs`
- `Scripts/GameUI2.cs`

To test them, select a game mode from the main menu and progress through the game objectives to observe the configured transitions.

### Custom Signals and PackedScene Instantiation

Add the exact script and scene locations for the custom signal and the `PackedScene.Instantiate<T>()` example after confirming the implementations in the version being submitted.

## Team Members and Contributions

### Mitansh Ngn (`Mitansh05`)

- Contributed primarily to player functionality and investing mechanics.
- Worked on building the game map.
- Created the game interface.

### Jaskeerat Singh (`Drackagon`)

- Assisted with the player system.
- Contributed to the investing mechanics.
- Assisted with bank upgrades and related gameplay functionality.

### Harsimarjit Singh (`harsimarjit2`)

- Focused primarily on split-screen functionality.
- Contributed to the split-screen interface.
- Helped obtain game assets.

### John Cartwright (`jcartwright2`)

- Assisted with split-screen functionality.
- Helped obtain game assets.
- Helped with the documentation.

## External Project Files

The project team should grant the teacher access to this folder so that any external project materials can be reviewed.

Game assets included in the repository are organized in the `Assets/` directory.

## Development Workflow

The team uses GitHub to organize project work, track tasks, and coordinate contributions.

The GitHub repository and project board provide the code, issues, task assignments, and linked pull requests:

[DA-BANK GitHub Repository](https://github.com/Drackagon/DA-BANK)

When adding or modifying features, use a descriptive feature or bug branch, commit changes with meaningful messages, link the relevant issue to the pull request, and request a collaborator review before merging.
