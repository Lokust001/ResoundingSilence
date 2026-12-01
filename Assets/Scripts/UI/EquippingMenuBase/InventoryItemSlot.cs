using UnityEngine;

public class InventoryItemSlot : HolderSlot
{
    public BaseUIMovableScriptable OwnedScriptable;

    public EquipItemSlot equippedSlot {  get; private set; }

    public bool ScriptableIsCarried;

    protected override void Awake()
    {
        base.Awake();
        RefreshDisplay();
    }

    public void SetOwnedItem(BaseUIMovableScriptable item)
    {
        OwnedScriptable = item;
        ScriptableIsCarried = false;
        RefreshDisplay();
    }

    public override bool TryTake(out ItemTransfer transfer)
    {
        transfer = default;

        if (OwnedScriptable == null || ScriptableIsCarried)
        {
            return false;
        }

        if (equippedSlot != null)
        {
            if (!equippedSlot.DetachForPickup(this))
            {
                return false;
            }
        }

        ScriptableIsCarried = true;
        RefreshDisplay();

        transfer = new(OwnedScriptable, this);
        return true;
    }

    public override bool CanAcceptItem(ItemTransfer transfer)
    {
        return transfer.IsValid &&
               transfer.Owner == this &&
               transfer.scriptable == OwnedScriptable &&
               ScriptableIsCarried;
    }

    public override bool TryPlace(ItemTransfer transfer)
    {
        if (!CanAcceptItem(transfer))
        {
            return false;
        }

        ScriptableIsCarried = false;
        RefreshDisplay();
        return true;
    }


    public bool CanEquipTo(EquipItemSlot slot)
    {
        return OwnedScriptable != null &&
               ScriptableIsCarried &&
               equippedSlot == null &&
               slot != null;
    }

    public void SetEquippedSlot(EquipItemSlot slot)
    {
        equippedSlot = slot;
        ScriptableIsCarried = false;
        RefreshDisplay();
    }

    public void ClearEquippedSlot(EquipItemSlot slot)
    {
        if (slot != equippedSlot)
        {
            return;
        }

        equippedSlot = null;
        RefreshDisplay();
    }

    public void RefreshDisplay()
    {
        BaseUIMovableScriptable dispScript =
            ScriptableIsCarried || equippedSlot != null ? null : OwnedScriptable;

        SetDisplayedSprite(dispScript);
    }

    public override void OnSelect()
    {
        base.OnSelect();

        UIPublicEvents.RequestTooltip?.Invoke(OwnedScriptable);
    }
}
