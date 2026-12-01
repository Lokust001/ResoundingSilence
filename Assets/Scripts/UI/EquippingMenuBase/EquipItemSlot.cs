using UnityEngine;

public class EquipItemSlot : HolderSlot
{
    public InventoryItemSlot EquippedOwner {  get; private set; }
    public BaseUIMovableScriptable equippedScriptable => EquippedOwner == null ? null : EquippedOwner.OwnedScriptable;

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

    public void RefreshDisplay()
    {
        SetDisplayedSprite(equippedScriptable);
    }

    public override void OnSelect()
    {
        base.OnSelect();

        UIPublicEvents.RequestTooltip?.Invoke(equippedScriptable);
    }
}
