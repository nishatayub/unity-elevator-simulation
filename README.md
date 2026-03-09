# Unity Elevator Simulation

This project is a 2D elevator simulation built in Unity.

## Features

- 3 independent elevators
- 4 floors (Ground, 1, 2, 3)
- Floor call buttons
- Nearest elevator dispatch logic
- Each elevator maintains its own request queue
- Smooth movement between floors
- Built using Unity 6

## How it works

When a floor button is pressed, the ElevatorManager calculates which elevator is closest to the requested floor and assigns the request to that elevator.

Each elevator processes its own request queue and moves smoothly between floors.

## Controls

Use the buttons on the left side to call an elevator to a specific floor.

## Tech

Unity 6  
C#