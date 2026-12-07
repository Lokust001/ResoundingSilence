/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: handles behavior for equipping menus.
* To Do:   N/A
*/

using System;
using UnityEngine;

public class EquippingBaseMenu : MonoBehaviour
{
    public bool IsHoldingItem;

    [NonSerialized]
    public ItemTransfer carriedItem;


    public CarriedItemBehavior CarriedVisual;

    public HolderSlot originSlot;

    bool mouseDragging;

    /// <summary>
    /// subscriptions
    /// </summary>
    private void OnEnable()
    {
        InputPublicEvents.Cancel += HandleCancel;
    }

    /// <summary>
    /// unsubscribes
    /// </summary>
    private void OnDisable()
    {
        InputPublicEvents.Cancel -= HandleCancel;
    }

    /// <summary>
    /// triggers submit on this slot
    /// </summary>
    /// <param name="target"></param>
    public void HandleSlotSubmit(HolderSlot target)
    {
        if (target == null)
        {
            return;
        }

        //holding nothing
        //pick something up
        if (!IsHoldingItem)
        {
            TryPickup(target);
            return;
        }

        //if submitting on what we're holding, place it
        if (target == originSlot)
        {
            CancelCarry();
            return;
        }

        //try to place the item
        TryPlace(target);
    }

    /// <summary>
    /// selects a slot
    /// </summary>
    /// <param name="target"></param>
    public void HandleSlotSelection(HolderSlot target)
    {
        if (!IsHoldingItem || mouseDragging)
        {
            return;
        }

        if (!InputManager.Instance.ControllerIsEnabled)
        {
            return;
        }

        CarriedVisual.MoveTo(target.rectTrans);
    }

    public bool TryReturnEquipmentInSlotToInventory(EquipItemSlot slot)
    {
        if (slot == null || slot.equippedScriptable == null || !slot.TryTake(out ItemTransfer transfer))
        {
            return false;
        }

        HolderSlot invSlot = transfer.Owner;

        if (!invSlot.TryPlace(transfer))
        {
            slot.TryPlace(transfer);
            return false;
        }

        return true;
    }

    /// <summary>
    /// picks up the item on a slot
    /// </summary>
    /// <param name="target"></param>
    private bool TryPickup(HolderSlot target)
    {
        //if we cant pick up anything
        if (!target.TryTake(out ItemTransfer transfer))
        {
            return false;
        }

        //if what we pick up is bad
        if (!transfer.IsValid)
        {
            return false;
        }

        //pick it up
        carriedItem = transfer;
        originSlot = target;
        IsHoldingItem = true;

        OnItemPickedUp(transfer);
        return true;
    }

    /// <summary>
    /// places an item in the slot
    /// </summary>
    /// <param name="target"></param>
    private void TryPlace(HolderSlot target)
    {
        if (!target.CanAcceptItem(carriedItem))
        {
            return;
        }

        bool hasDisplacedScr = target.TryTake(out ItemTransfer displacedScr);


        //if we displaced a scr and it cant go back to owner, place it back and return
        if (hasDisplacedScr)
        {
            if (!displacedScr.IsValid ||
                displacedScr.Owner == null ||
                !displacedScr.Owner.CanAcceptItem(displacedScr))
            {

                target.TryPlace(displacedScr);
                return;
            }
        }

        //try to place the carried item
        if (!target.TryPlace(carriedItem))
        {
            if (hasDisplacedScr)
            {
                target.TryPlace(displacedScr);
            }
        }

        if (hasDisplacedScr)
        {
            //try to return the displaced scr to its owner
            if (!displacedScr.Owner.TryPlace(displacedScr))
            {
                //rollback if we cant
                target.TryTake(out ItemTransfer placedItem);

                target.TryPlace(displacedScr);
                originSlot.TryPlace(placedItem);

                return;
            }
        }

        FinishCarry();
    }

    /// <summary>
    /// cancels carrying an item
    /// </summary>
    private void CancelCarry()
    {
        if (!IsHoldingItem)
        {
            return;
        }

        //put the carried item back
        if (originSlot.TryPlace(carriedItem))
        {
            FinishCarry();
        }
    }

    /// <summary>
    /// done holding an item
    /// </summary>
    private void FinishCarry()
    {
        ItemTransfer prevItem = carriedItem;

        carriedItem = default;
        originSlot = null;
        IsHoldingItem = false;

        OnItemPlaced(prevItem);
    }

    /// <summary>
    /// start dragging the item
    /// </summary>
    /// <param name="source"></param>
    /// <param name="mousePos"></param>
    public void BeginMouseDrag(HolderSlot source, Vector2 mousePos)
    {
        if (IsHoldingItem)
        {
            return;
        }

        if (!TryPickup(source))
        {
            return;
        }


        mouseDragging = true;

        CarriedVisual.MoveTo(mousePos);
    }

    /// <summary>
    /// update the mouse dragging
    /// </summary>
    /// <param name="mousePos"></param>
    public void UpdateMouseDrag(Vector2 mousePos)
    {
        if (!mouseDragging || !IsHoldingItem)
        {
            return;
        }

        CarriedVisual.MoveTo(mousePos);
    }

    /// <summary>
    /// drop the carried item in the slot
    /// </summary>
    /// <param name="target"></param>
    public void DropOnSlot(HolderSlot target)
    {
        if (!mouseDragging || !IsHoldingItem)
        {
            return;
        }

        TryPlace(target);
    }

    /// <summary>
    /// stop dragging the mouse
    /// </summary>
    public void EndMouseDrag()
    {
        if (!mouseDragging)
        {
            return;
        }

        mouseDragging = false;

        if (IsHoldingItem)
        {
            CancelCarry();
        }
    }

    /// <summary>
    /// cancel holding the item
    /// </summary>
    private void HandleCancel()
    {
        if (IsHoldingItem)
        {
            CancelCarry();
        }
    }

    /// <summary>
    /// when an item is picked up
    /// </summary>
    /// <param name="transfer"></param>
    protected virtual void OnItemPickedUp(ItemTransfer transfer)
    {
        CarriedVisual.Show(transfer, originSlot.rectTrans);
    }

    /// <summary>
    /// when an item is placed
    /// </summary>
    /// <param name="transfer"></param>
    protected virtual void OnItemPlaced(ItemTransfer transfer)
    {
        CarriedVisual.Hide();
    }
}

public struct ItemTransfer
{
    public BaseUIMovableScriptable scriptable { get; private set; }
    public HolderSlot Owner { get; private set; }

    /// <summary>
    /// constructor
    /// </summary>
    /// <param name="scriptable"></param>
    /// <param name="owner"></param>
    public ItemTransfer(BaseUIMovableScriptable scriptable, HolderSlot owner)
    {
        this.scriptable = scriptable;
        Owner = owner;
    }

    public bool IsValid => scriptable != null && Owner != null;
}
