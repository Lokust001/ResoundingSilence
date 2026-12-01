using System;
using UnityEngine;

public class EquippingBaseMenu : MonoBehaviour
{
    public bool IsHoldingItem;

    [NonSerialized]
    public ItemTransfer carriedItem;


    public NewCarriedItemBehavior CarriedVisual;

    public HolderSlot originSlot;

    bool mouseDragging;

    private void OnEnable()
    {
        InputPublicEvents.Cancel += HandleCancel;
    }

    private void OnDisable()
    {
        InputPublicEvents.Cancel -= HandleCancel;
    }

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

    private void TryPickup(HolderSlot target)
    {
        //if we cant pick up anything
        if (!target.TryTake(out ItemTransfer transfer))
        {
            return;
        }

        //if what we pick up is bad
        if (!transfer.IsValid)
        {
            return;
        }

        //pick it up
        carriedItem = transfer;
        originSlot = target;
        IsHoldingItem = true;

        OnItemPickedUp(transfer);
    }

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

    private void FinishCarry()
    {
        ItemTransfer prevItem = carriedItem;

        carriedItem = default;
        originSlot = null;
        IsHoldingItem = false;

        OnItemPlaced(prevItem);
    }

    public void BeginMouseDrag(HolderSlot source, Vector2 mousePos)
    {
        if (IsHoldingItem)
        {
            return;
        }

        TryPickup(source);

        if (!IsHoldingItem)
        {
            return;
        }

        mouseDragging = true;

        CarriedVisual.MoveTo(mousePos);
    }

    public void UpdateMouseDrag(Vector2 mousePos)
    {
        if (!mouseDragging || !IsHoldingItem)
        {
            return;
        }

        CarriedVisual.MoveTo(mousePos);
    }

    public void DropOnSlot(HolderSlot target)
    {
        if (!mouseDragging || !IsHoldingItem)
        {
            return;
        }

        TryPlace(target);
    }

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

    private void HandleCancel()
    {
        if (IsHoldingItem)
        {
            CancelCarry();
        }
    }

    protected virtual void OnItemPickedUp(ItemTransfer transfer)
    {
        CarriedVisual.Show(transfer, originSlot.rectTrans);

        //add in animations here later
    }

    protected virtual void OnItemPlaced(ItemTransfer item)
    {
        CarriedVisual.Hide();

        //add in animations here later
    }
}

public struct ItemTransfer
{
    public BaseUIMovableScriptable scriptable { get; private set; }
    public HolderSlot Owner { get; private set; }

    public ItemTransfer(BaseUIMovableScriptable scriptable, HolderSlot owner)
    {
        this.scriptable = scriptable;
        Owner = owner;
    }

    public bool IsValid => scriptable != null && Owner != null;
}
