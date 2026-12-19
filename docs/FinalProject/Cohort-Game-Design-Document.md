# Game Design Document

>**Game Design Document Outline**

*A game design document is a blueprint from which a game is to be built.  As such, every single detail necessary to build the game should be addressed.  The larger the team and the longer the design and development cycle, the more critical is the need.  For your purpose, the intent is to capture as much as possible of your design.  I want you to think big…bigger than what you are able to develop.  I also want you to be clear about what the software delivers and what the design entails.  My recommendation is that you define the ultimate game and then clarify what it is that you have developed.  If you are finding it too difficult to do that, you may produce too documents.*

## Overview

## Links:
- Playable Game: https://moonlitaria.itch.io/cohort
- Source Repository: https://github.com/jtc62/jtc62-it265-001-f2026/tree/main/docs/FinalProject
- Presentation and Instructions: https://docs.google.com/presentation/d/1y7gNLwf7fn-aOoWo1RalnOVoSpr8qNt7uZPikiwjxQ8/edit

### Game Concept
I wanted the title of the game to represent the gameplay which revolves around controlling a squadron of soldiers that you personally chose. In this case, I went with the word "Cohort" instead of something like "Squad" (a game by that name already exists), "Platoon" seems too big a scale.

The player takes the role of a Mercenary Commander taking command of a squadron of units to fight against another player. The types of units that the player can select range from squads of Rifleman, Gun Emplacements, and even armored vehicles like tanks.

### Genre
Turn-Based, Deck Builder, Military, Strategy, PvP

### Target Audience
For players who like to build and theory craft different team lineups in games to cater to certain situations or themes.

### Game Flow Summary
The players start the game off by selecting their loadouts of Units and Equipment, with tooltips being visible to both to check the stats of each unit. The device is then passed to the second player and they do the same. Afterwards, the two players then deploy their Units on the field, selecting the slots in which they want to place their units in, since in this game, certain attacks can hit certain spots so players would have to keep this in mind when placing their units, although they are able to move later on during Combat. After both players deploy their Units, they are put into combat in which the goal of the game is to defeat all of the opponent's Units by reducing each Units' health to zero. The player can use attacks, special attacks that require an energy source called Orders, and Equipment cards that they selected in the army builder.

### Look and Feel
The look and feel of the game is supposed to be a military theme in which the player feels like they are commanding Units in a military environment, with the energy resource, Orders, being direct radio transmissions from the player to their Units. It's to be less sci-fi military and more realistic military in terms of technology.

## Gameplay and Mechanics

### Gameplay
Each player controls a squadron of units that will be deployed onto a field consisting of 4 Spaces called [Ranks]. [Ranks] on the field are numbered 1-4, scaling upward depending on what side each player is on, visualized below:

Player 1 4-3-2-1 |CENTER| 1-2-3-4 Player 2

Units will take 1-3 [Ranks], depending on Unit Type and strength. Players will choose as many Units that can fit onto their side of the field. For example, a player may choose four [Infantry] type Units that take up one [Rank] each, while another may choose a [Vehicle] that takes up 2 [Rank]s, along with two [Infantry] units. Although, this may be expanded to 6 Ranks at the suggestion of playtesters.

#### Game progression
There is not much progression between sessions aside from knowledge on how units interact with each other. As for progression throughout the game, as Units decrease from being defeat by the opposing player, the player has to make more informed choices on what to do next by taking into account their current Orders (Energy), unit position on the field, and current Equipment in hand.

#### Mission/challenge Structure
There is only one "mission/level" in the game and it is the play session that someone has with another player. As for how the challenge is structured, since you can't predict what units and equipment your opponent chose, you'd have to think about what bases you need to cover during the loadout building phase and then adapt to the changing situation during combat.

#### Puzzle Structure
There's not much puzzle structure to Cohort outside of maybe deciding which unit to place where when initially placing units, or deciding whether or not to focus on one enemy unit over the other depending on who is the bigger threat.

#### Objectives
The Objective of the game is to defeat all of the opposing players' Units while keeping your own Units alive.

#### Play Flow
The game flows for the player once they understand what each of their Units and Equipment pieces do and starts thinking about what move to do next while the opponent is doing theirs, thinking about what to do if something goes wrong such as one of their own units suddenly being defeated or the enemy player playing an Equipment card that has a huge impact on the field.

### Mechanics
What are the rules to the game, both implicit and explicit.  This is the model of the universe that the game works under.  Think of it as a simulation of a world, how do all the pieces interact?  This actually can be a very large section.

#### Physics
Since this game happens in a 2D space and combat is turn based, there are no physics components in the game.

#### Movement
Since this is a card-based game, movement only occurs a player's side of the field in which they can shift their units around to different positions.

#### Objects
Other than the Equipment cards, there are no other Objects. Since these are cards, they are only held in a player's hand and can only be used or discarded as a form of interaction.

#### Actions
Players mainly use buttons to select units and equipment during the ArmyBuilder scene, to place units in the UnitDeployment scene, and to select which units to attack with and which units to attack during the combat scene. Players may also hover their mouse over certain Unit buttons for more information.

#### Combat
Combat is Turn-based between two players in which players act in turns per phase. Each unit can perform an action at least once per Phase depending on the specific Unit. After a unit has acted, remove an Action from the Unit, and then the opponent gets to act with one of their Units. After a unit has no more Actions, it cannot act for the rest of the Phase. A Phase ends when both players' units have no more action tokens. Upon Phase ending, both players' units regain all of their actions back. At the beginning of each phase, each player draws 2 equipment cards randomly from the 6 equipment loadout that they formed initially, as well as gaining 2 Orders (energy) by default, this can be increased/decreased with certain Units or Equipment.

#### Economy
The economy of this game has multiple values, such as Health, Armor, Actions, Orders, and Equipment. Although I'd say that the most important economy parts of the game are the Actions and Orders, as they permit which Unit is allowed to act during that phase, and Orders are a powerful energy resource that can turn the tide of the battle if used correctly, such as using an Order to fire an Anti-Tank Launcher at a Vehicle instead of using the Order to heal a unit, or vice versa. Most game-changing moves are focused around these Orders, so it's important to know when to use them and when to save them.

#### Screen Flow
The ArmyBuilder scene is the loadout builder for each player and displays the roster of units and available equipment choices, as well as their descriptions of what they do. It also shows what has been currently selected. After both players select their loadouts, they are then taken to the UnitDeployment scene in which they get to place their units on the field, still being able to access the information on what each unit does in case they forgot or need a refresher. After that, the players are finally taken to the Combat scene in which the two players fight off against each other using their Unit actions and Equipment.

### Game Options
So far, there are no alternate options in the current build, although a proposed option from playtesters is the addition of a gamemode with 6 Rank slots instead of the default 4.

### Replay and Savings
There are currently no implementations to Saves between games as it is meant to be played in one complete session with another player. Replay can be achieved after a player wins a game.

### Cheats and Easter Eggs
There are currently no implemented Cheats or Easter Eggs in the game.

## The Story, Setting, and Character

### Story and Narrative
As of now, there currently is no clear Story and Narrative for the game outside of the original idea that the two players are rival Mercenary factions fighting for territory.

### Game World
Like previously stated, there is currently no outside world building save for the original premise of the game.

#### General look and feel of the World
The "world" should feel serious as the game is taking place in a military setting.

#### Areas
Save for the play area and pre-combat Scenes, which is mainly UI, there are currently no other areas in the world.

### Characters
Units in this game aren't given any names or backstories, as the emotion I want to invoke is that of a Commander leading their hand picked squadron to victory, forging a story of their own through battle.

## Levels

### Playing Levels
There are no "levels" per say, only what occurs during a play session.

### Training level
N/A in this build of the game.

## Interface

### Visual System
Cohort uses 2D Unity and therefore relies on UI elements like Panels to display Unit information such as their actions, their health values, and the number of actions they have remaining in the current phase.

### Control System
The player controls the game when it is their Turn, in which they will select either a Unit or a piece of Equipment they have and then choose to use it on an enemy Unit of their selection.

### Audio, Music, Sound Effects
N/A in this build of the game.

### Help System
N/A in this build of the game

## Artificial Intelligence

### Opponent and Enemy AI
The Opponent in this game is an enemy player, so there is no AI.

### Non-combat and Friendly Characters
The Opponent in this game is an enemy player, so there is no AI.

### Support AI
The Opponent in this game is an enemy player, so there is no AI.

## Technical

### Target Hardware
Intended for play on PC

### Development Hardware and Software (including game engine)
Unity 2D

### Network requirements
WiP: 

## Game Art
Mainly Stock Images and Placeholder Imgs from the Internet

Source: [cs.unc.edu](http://wwwx.cs.unc.edu/Courses/comp585-s11/585GameDesignDocumentTemplate.docx)
