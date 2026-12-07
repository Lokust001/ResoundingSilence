/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: Public events for the Ui system.
* To Do:   N/A
*/

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class UIPublicEvents
{
    public static Action HideOpenMenus;

    public static Action<UiMenuType> UpdateUIManagerStack;

    public static Action CurrentMenuClosed;

    #region PlayerHUD

    public static Action<SideObjective> UpdateHUDHuntObjs;

    public static Action UpdatePlayerHealthSlider;

    public static Action UpdatePlayerEXPSlider;

    public static Action<CooldownUIController.CooldownToUpdate, float, float> UpdateHUDCooldownUI;
    public static Action<CooldownUIController.CooldownToUpdate> ImmediatelyRefreshCooldown;

    public static Action<Sprite, Sprite, CooldownUIController.CooldownToUpdate> ChangeCooldownImages;

    public static Action<string> UpdateCollectionBanner;

    public static Action UpdateGameTimerUI;

    #endregion
    
    public static Action<bool> FullscreenUIMenuOpened;

    #region UpgradeMenu

    public static Action UpgradeMenuOpened;
    public static Action UpgradeMenuClosed;
    public static Action UpgradeGridInitialized;

    public static Action<Vector2> UpdateCarriedItemPosition;

    public static Action NewPinPlacedInTile;

    public static Action<PinScriptable> PinChangedOnWeapon;

    public static Action InventoryUpdated;

    #endregion

    #region Tooltips

    public static Action<TMP_Text> SetNewTooltipTextObject;

    public static Action<BaseScriptableObject> RequestTooltip;

    public static Action CloseTooltip;

    #endregion

    #region SettingsMenu

    public static Action SettingsMenuOpened;

    public static Action SettingsMenuClosed;

    public static Action FullscreenChanged;

    public static Action TargetDisplayChanged;

    #endregion

    #region TarotMenu

    public static Action TarotMenuOpened;

    public static Action TarotMenuClosed;

    #endregion

    #region HuntBoard

    public static Action<SideObjective, RewardGiver> UpdateHuntBoardData;

    public static Action<SideObjective> RewardsForObjectiveClaimed;

    #endregion
}
