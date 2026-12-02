/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: controls equip slots on equip menus.
* To Do:   N/A
*/

using UnityEngine;

public class EquipItemSlot : HolderSlot
{
    public InventoryItemSlot EquippedOwner {  get; private set; }
    public BaseUIMovableScriptable equippedScriptable => EquippedOwner == null ? null : EquippedOwner.OwnedScriptable;

    /// <summary>
    /// if this slot can take in an item
    /// </summary>
    /// <param name="transfer"></param>
    /// <returns></returns>
    public override bool CanAcceptItem(ItemTransfer transfer)
    {
        if (!transfer.IsValid)
        {
            return false;
        }

        if (transfer.Owner is not InventoryItemSlot owner)
        {
            return false;
        }

        return owner.CanEquipTo(this);
    }

    /// <summary>
    /// Tries to place the transfer in here
    /// </summary>
    /// <param name="transfer"></param>
    /// <returns></returns>
    public override bool TryPlace(ItemTransfer transfer)
    {
        if (EquippedOwner != null || !CanAcceptItem(transfer))
        {
            return false;
        }

        InventoryItemSlot owner = (InventoryItemSlot)transfer.Owner;

        EquippedOwner = owner;
        owner.SetEquippedSlot(this);

        RefreshDisplay();

        return true;
    }

    /// <summary>
    /// tries to take the item out of here
    /// </summary>
    /// <param name="transfer"></param>
    /// <returns></returns>
    public override bool TryTake(out ItemTransfer transfer)
    {
        transfer = default;

        if (EquippedOwner == null)
        {
            return false;
        }

        InventoryItemSlot owner = EquippedOwner;

        if (!DetachForPickup(owner))
        {
            return false;
        }

        transfer = new ItemTransfer(owner.OwnedScriptable, owner);

        return true;
    }

    /// <summary>
    /// detaches the item in here
    /// </summary>
    /// <param name="slot"></param>
    /// <returns></returns>
    public bool DetachForPickup(InventoryItemSlot slot)
    {
        if (EquippedOwner != slot)
        {
            return false;
        }

        EquippedOwner = null;

        slot.ScriptableIsCarried = true;

        slot.ClearEquippedSlot(this);
        
        RefreshDisplay();

        return true;
    }

    /// <summary>
    /// refreshes the slot visual
    /// </summary>
    public void RefreshDisplay()
    {
        SetDisplayedSprite(equippedScriptable);
    }

    /// <summary>
    /// triggers tooltip
    /// </summary>
    public override void OnSelect()
    {
        base.OnSelect();

        UIPublicEvents.RequestTooltip?.Invoke(equippedScriptable);
    }
}
