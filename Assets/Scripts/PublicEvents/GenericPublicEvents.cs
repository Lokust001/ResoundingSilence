/*
* Author: Tyler
* Contributors:
* Last Modified: 11/19/2026
* Summary: Stores the public events that don't fit in other public 
*          event scripts.
* To Do:   Add more events as needed.
*/

using System;
using UnityEngine;

public static class GenericPublicEvents
{
    public static Action<BaseWeaponBehaviour> SetCurrentWeapon;

    public static Action<int, BaseWeaponScriptable> EquipWeaponInSlot;
    public static Action AllManagersInitialized;

    public static Action StartGamePressed;

    public static Action<PlayerController> PlayerSpawnedIn;

    public static Action ReturnToMainMenu;

    public static Action<BaseEnemyScriptable> EnemyDies;

    public static Action RestartGame;

    public static Action LeavingMainMenu;
}
