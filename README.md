# PBO-Tugas-Remidi

# Space Invaders

A classic Space Invaders-inspired 2D arcade shooting game developed using **C#** and **Windows Forms (.NET 8)** as part of a Programming Object-Oriented (PBO) remedial project.

Players control a spaceship, shoot incoming aliens, avoid enemy attacks, and survive through increasingly challenging levels.

## Features

### Core Gameplay
- Player movement using keyboard controls.
- Shooting projectiles to defeat enemies.
- Multiple enemy types with different characteristics.
- Collision detection between projectiles, enemies, and the player.
- Player health (HP) and score tracking.
- Game Over system with restart functionality.

### Additional Features

**1. Level System**
- The game starts at Level 1.
- A new level begins after all enemies in the current level are defeated.
- The number of enemies increases as the level progresses.
- Different enemy types appear at higher levels.

**2. Double Shot Power-Up**
- Enemies have a 20% chance of dropping a power-up when defeated.
- Players can collect the power-up by touching it.
- Enables the player to shoot two projectiles simultaneously.
- The effect lasts for 5 seconds.

## Enemy Types

| Enemy | Characteristics |
|---|---|
| Alien Biasa | Standard enemy with normal movement speed. |
| Alien Cepat | Faster enemy with higher movement speed. |
| Alien Kuat | Strong enemy that requires multiple hits to defeat. |

## Controls

| Key | Action |
|---|---|
| A / Left Arrow | Move left |
| D / Right Arrow | Move right |
| Space | Shoot |
| R | Restart after Game Over |

## Technologies Used

- C#
- .NET 8
- Windows Forms
- Visual Studio Code
- Git & GitHub

## Object-Oriented Programming Concepts

This project applies the four fundamental OOP concepts:

- **Encapsulation:** Uses private fields and controlled property access to protect object data.
- **Inheritance:** Enemy classes inherit from the abstract `Musuh` class, while game objects inherit from `ObjekGame`.
- **Polymorphism:** Enemy types implement their own behavior through method overriding, including `Update()`, `Draw()`, and `TerimaDamage()`.
- **Abstraction:** Abstract classes define common structures and behaviors for game objects and enemies.

## Project Structure

```text
SpaceInvaders/
├── Managers/
│   ├── GameManager.cs
│   ├── LevelManager.cs
│   └── ScoreManager.cs
│
├── Models/
│   ├── ObjekGame.cs
│   ├── Pemain.cs
│   ├── Musuh.cs
│   ├── AlienBiasa.cs
│   ├── AlienCepat.cs
│   ├── AlienKuat.cs
│   ├── Peluru.cs
│   └── PowerUp.cs
│
├── Form1.cs
├── Form1.Designer.cs
├── Program.cs
└── SpaceInvaders.csproj
```

Link Youtube : https://youtu.be/OTB66cVYXPk?si=C0nTrdGROxe2TyGO