// StayWithTheRide.cs
// Stay With The Ride - GTA V Legacy (Single Player)
// Helps keep NPC passengers in the vehicle after the player jacks it.

using System;
using System.Collections.Generic;
using GTA;
using GTA.Native;

public class StayWithTheRide : Script
{
    // Ped config flags
    private const int StayInCarOnJack = 27;
    private const int DisablePanicInVehicle = 229;

    private class OriginalFlags
    {
        public bool StayInCarOnJack;
        public bool DisablePanicInVehicle;
    }

    private readonly Dictionary<int, OriginalFlags> _savedFlags = new Dictionary<int, OriginalFlags>();

    public StayWithTheRide()
    {
        Interval = 100;
        Tick += OnTick;
        Aborted += OnAborted;
    }

    private void OnTick(object sender, EventArgs e)
    {
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists())
        {
            RestoreAll();
            return;
        }

        Vehicle targetVehicle = null;

        // While the player is attempting to enter/jack a vehicle, set the flags
        // before the jacking animation finishes, so passengers have less chance
        // to start their exit/flee reaction.
        Vehicle tryingVehicle = Function.Call<Vehicle>(Hash.GET_VEHICLE_PED_IS_TRYING_TO_ENTER, player.Handle);
        int tryingSeat = Function.Call<int>(Hash.GET_SEAT_PED_IS_TRYING_TO_ENTER, player.Handle);
        if (tryingVehicle != null && tryingVehicle.Exists() && tryingSeat == -1)
        {
            targetVehicle = tryingVehicle;
        }

        // Keep applying while the player is actually driving the vehicle.
        if (player.IsInVehicle())
        {
            Vehicle currentVehicle = player.CurrentVehicle;
            if (currentVehicle != null && currentVehicle.Exists())
            {
                Ped driver = Function.Call<Ped>(Hash.GET_PED_IN_VEHICLE_SEAT, currentVehicle.Handle, -1, false);
                if (driver != null && driver.Exists() && driver.Handle == player.Handle)
                {
                    targetVehicle = currentVehicle;
                }
                else if (targetVehicle == null)
                {
                    // Player is a passenger in another person's vehicle; don't affect it.
                    targetVehicle = null;
                }
            }
        }

        HashSet<int> activeHandles = new HashSet<int>();

        if (targetVehicle != null && targetVehicle.Exists())
        {
            int passengerCount = Function.Call<int>(Hash.GET_VEHICLE_MAX_NUMBER_OF_PASSENGERS, targetVehicle.Handle);
            // Seat 0 is front passenger; following indices are rear/extra seats.
            for (int seat = 0; seat < passengerCount; seat++)
            {
                Ped passenger = Function.Call<Ped>(Hash.GET_PED_IN_VEHICLE_SEAT, targetVehicle.Handle, seat, false);
                if (passenger == null || !passenger.Exists() || passenger.Handle == player.Handle)
                    continue;

                activeHandles.Add(passenger.Handle);
                ApplyFlags(passenger);
            }
        }

        // Restore flags on NPCs that are no longer passengers in the target car.
        List<int> toRemove = new List<int>();
        foreach (KeyValuePair<int, OriginalFlags> entry in _savedFlags)
        {
            if (!activeHandles.Contains(entry.Key))
            {
                RestorePedFlags(entry.Key, entry.Value);
                toRemove.Add(entry.Key);
            }
        }

        foreach (int handle in toRemove)
            _savedFlags.Remove(handle);
    }

    private void ApplyFlags(Ped ped)
    {
        if (!_savedFlags.ContainsKey(ped.Handle))
        {
            OriginalFlags original = new OriginalFlags();
            original.StayInCarOnJack = Function.Call<bool>(Hash.GET_PED_CONFIG_FLAG, ped.Handle, StayInCarOnJack, true);
            original.DisablePanicInVehicle = Function.Call<bool>(Hash.GET_PED_CONFIG_FLAG, ped.Handle, DisablePanicInVehicle, true);
            _savedFlags.Add(ped.Handle, original);
        }

        Function.Call(Hash.SET_PED_CONFIG_FLAG, ped.Handle, StayInCarOnJack, true);
        Function.Call(Hash.SET_PED_CONFIG_FLAG, ped.Handle, DisablePanicInVehicle, true);
    }

    private void RestorePedFlags(int handle, OriginalFlags original)
    {
        if (!Function.Call<bool>(Hash.DOES_ENTITY_EXIST, handle))
            return;

        Function.Call(Hash.SET_PED_CONFIG_FLAG, handle, StayInCarOnJack, original.StayInCarOnJack);
        Function.Call(Hash.SET_PED_CONFIG_FLAG, handle, DisablePanicInVehicle, original.DisablePanicInVehicle);
    }

    private void RestoreAll()
    {
        foreach (KeyValuePair<int, OriginalFlags> entry in _savedFlags)
            RestorePedFlags(entry.Key, entry.Value);

        _savedFlags.Clear();
    }

    private void OnAborted(object sender, EventArgs e)
    {
        RestoreAll();
    }
}
