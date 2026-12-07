/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: This controls the inventory slots.
* To Do:   N/A
*/

public class InventoryItemSlot : HolderSlot
{
    public BaseUIMovableScriptable OwnedScriptable;

    public EquipItemSlot equippedSlot {  get; private set; }

    public bool ScriptableIsCarried;

    /// <summary>
    /// refs
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        RefreshDisplay();
    }

    /// <summary>
    /// sets the item that this slot owns
    /// </summary>
    /// <param name="item"></param>
    public void SetOwnedItem(BaseUIMovableScriptable item)
    {
        OwnedScriptable = item;
        ScriptableIsCarried = false;
        RefreshDisplay();
    }

    /// <summary>
    /// player tries to take the item from this slot
    /// </summary>
    /// <param name="transfer"></param>
    /// <returns></returns>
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

    /// <summary>
    /// if this slot can accept the item
    /// </summary>
    /// <param name="transfer"></param>
    /// <returns></returns>
    public override bool CanAcceptItem(ItemTransfer transfer)
    {
        return transfer.IsValid &&
               transfer.Owner == this &&
               transfer.scriptable == OwnedScriptable &&
               ScriptableIsCarried;
    }

    /// <summary>
    /// tries to place an item here
    /// </summary>
    /// <param name="transfer"></param>
    /// <returns></returns>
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

    /// <summary>
    /// if the slot can be equipped to from this slot
    /// can be overwritten later to include conditional slots
    /// </summary>
    /// <param name="slot"></param>
    /// <returns></returns>
    public bool CanEquipTo(EquipItemSlot slot)
    {
        return OwnedScriptable != null &&
               ScriptableIsCarried &&
               equippedSlot == null &&
               slot != null;
    }

    /// <summary>
    /// sets the slot thats equipping this item
    /// </summary>
    /// <param name="slot"></param>
    public void SetEquippedSlot(EquipItemSlot slot)
    {
        equippedSlot = slot;
        ScriptableIsCarried = false;
        RefreshDisplay();
    }
    
    /// <summary>
    /// stops equipping this slot
    /// </summary>
    /// <param name="slot"></param>
    public void ClearEquippedSlot(EquipItemSlot slot)
    {
        if (slot != equippedSlot)
        {
            return;
        }

        equippedSlot = null;
        RefreshDisplay();
    }

    /// <summary>
    /// refreshes the slot visual
    /// </summary>
    public void RefreshDisplay()
    {
        BaseUIMovableScriptable dispScript =
            ScriptableIsCarried || equippedSlot != null ? null : OwnedScriptable;

        SetDisplayedSprite(dispScript);
    }

    /// <summary>
    /// selects the item
    /// </summary>
    public override void OnSelect()
    {
        base.OnSelect();

        UIPublicEvents.RequestTooltip?.Invoke(OwnedScriptable);
    }

    /// <summary>
    /// re grabs the scriptable and sets it to this slot
    /// </summary>
    public void ReturnEquippedScriptableToSlot()
    {
        if (equippedSlot != null)
        {
            equippedSlot.TryTake(out ItemTransfer trash);
        }

        equippedSlot = null;
        ItemTransfer scr = new(OwnedScriptable, this);

        TryPlace(scr);
    }
}
