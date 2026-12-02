/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: controls the tarot menu.
* To Do:   N/A
*/

using TMPro;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class NewTarotCardController : MenuBase
{
    [SerializeField]
    private TMP_Text tooltipText;

    [SerializeField]
    private List<InventoryItemSlot> inventory;

    [SerializeField]
    private List<EquipItemSlot> equipment;

    bool initialized;

    /// <summary>
    /// refs
    /// </summary>
    protected override void MenuOpenedSucessfully()
    {
        base.MenuOpenedSucessfully();

        if (!initialized)
        {
            PopulateMenu();
        }

        UIPublicEvents.SetNewTooltipTextObject?.Invoke(tooltipText);
    }

    /// <summary>
    /// populates the inventory with the tarots in the static
    /// </summary>
    /// <exception cref="System.Exception"></exception>
    private void PopulateMenu()
    {
        
        int count = 0;
        foreach (TarotScriptable tarot in StaticDataManager.Instance.tarotCards)
        {
            //if the inventory already has a copy of the tarot card, skip to the next loop
            if (inventory.Find(x => x.OwnedScriptable == tarot))
            {
                continue;
            }

            InventoryItemSlot nextAvailableHolder = inventory.FirstOrDefault(x => x.OwnedScriptable == null);

            if (nextAvailableHolder == null)
            {
                throw new System.Exception("Tried to place a tarot card but had no empty slots");
            }

            nextAvailableHolder.SetOwnedItem(tarot);
            count++;
        }

        defaultSelectable = inventory[0];
        initialized = true;
    }

    /// <summary>
    /// when the player moves from tarot to play game
    /// </summary>
    public void FinishedInTarotMenu()
    {
        SendTarotCardsToMidRun();
        GenericPublicEvents.StartGamePressed?.Invoke();
        UIPublicEvents.UpdateUIManagerStack?.Invoke(UiMenuType.PlayerHUD);
    }

    /// <summary>
    /// tells the midrun what tarots the player equipped
    /// </summary>
    private void SendTarotCardsToMidRun()
    {
        foreach (EquipItemSlot equip in equipment)
        {
            if (equip.equippedScriptable != null)
            {
                if (equip.equippedScriptable is TarotScriptable tarot)
                {
                    MidRunDataManager.Instance.EnableTarotCard(tarot.heldTarot);
                }
            }
        }
    }
}
