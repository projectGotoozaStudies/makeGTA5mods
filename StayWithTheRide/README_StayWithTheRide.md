# Stay With The Ride

A small ScriptHookVDotNet script for **GTA V Legacy single-player**.

Stay With The Ride helps NPC passengers remain in a vehicle when the player hijacks it. It applies passenger behavior flags while the player is attempting to take the driver seat and while the player is driving the vehicle. When an NPC is no longer a passenger in the target vehicle, the script restores the flags it saved.

## Requirements

- Grand Theft Auto V **Legacy** (single-player)
- ScriptHookV
- ScriptHookVDotNet 3

## Installation

1. Make sure ScriptHookV and ScriptHookVDotNet 3 are installed and working.
2. Copy `StayWithTheRide.cs` into the GTA V `scripts` folder.
   - If you do not have a `scripts` folder, create one in the GTA V Legacy game directory.
3. Launch GTA V Legacy in single-player.

## How it works

- Detects when the player is trying to enter a vehicle's driver seat.
- Applies settings to the other occupied passenger seats.
- Continues applying them while the player is driving the vehicle.
- Restores the passengers' original settings when they are no longer passengers in the target vehicle, or when the script is stopped.

The script checks periodically (every 100 ms). It is designed to reduce passenger exit and panic reactions; it does not forcibly lock NPCs into seats, and other scripts or game situations may still cause passengers to leave.

## Notes

- Single-player only. Do not use in GTA Online.
- This script is provided as-is. Back up your game and mod setup before installing new scripts.
