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

    protected override void MenuOpenedSucessfully()
    {
        base.MenuOpenedSucessfully();

        if (!initialized)
        {
            PopulateMenu();
        }

        UIPublicEvents.SetNewTooltipTextObject?.Invoke(tooltipText);
    }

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

    public void FinishedInTarotMenu()
    {
        SendTarotCardsToMidRun();
        GenericPublicEvents.StartGamePressed?.Invoke();
        UIPublicEvents.UpdateUIManagerStack?.Invoke(UiMenuType.PlayerHUD);
    }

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
