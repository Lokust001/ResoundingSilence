/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: This is the base of the inventory and equipment slots.
* To Do:   N/A
*/

using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(GenericButtonAnimations))]
[RequireComponent(typeof(SlotVisual))]
public abstract class HolderSlot : SelectableBase, IDragHandler, IBeginDragHandler, IEndDragHandler, IDropHandler
{
    protected EquippingBaseMenu menu;

    protected SlotVisual slotVisual;

    private GenericButtonAnimations animator;

    /// <summary>
    /// refs
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        menu = GetComponentInParent<EquippingBaseMenu>();
        slotVisual = GetComponent<SlotVisual>();
        animator = GetComponent<GenericButtonAnimations>();
    }

    public abstract bool TryTake(out ItemTransfer transfer);

    public abstract bool CanAcceptItem (ItemTransfer transfer);

    public abstract bool TryPlace (ItemTransfer transfer);

    /// <summary>
    /// when submitted
    /// </summary>
    public override void OnSubmit()
    {
        animator.Submit();
        if (menu != null)
        {
            menu.HandleSlotSubmit(this);
        }
    }

    /// <summary>
    /// when selected
    /// </summary>
    public override void OnSelect()
    {
        animator.Select();

        if (menu != null)
        {
            menu.HandleSlotSelection(this);
        }
    }

    /// <summary>
    /// when deselected
    /// </summary>
    public override void OnDeselect()
    {
        animator.DeSelect();
    }


    /// <summary>
    /// when the player starts dragging on this
    /// </summary>
    /// <param name="eventData"></param>
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (MenuOwner == null || !MenuOwner.IsActive)
        {
            return;
        }

        if (menu == null)
        {
            return;
        }

        menu.BeginMouseDrag(this, eventData.position);
    }

    /// <summary>
    /// when the player drags in this
    /// </summary>
    /// <param name="eventData"></param>
    public void OnDrag(PointerEventData eventData)
    {
        if (menu == null)
        {
            return;
        }

        menu.UpdateMouseDrag(eventData.position);
    }

    /// <summary>
    /// when the player stops dragging on this
    /// </summary>
    /// <param name="eventData"></param>
    public void OnEndDrag(PointerEventData eventData)
    {
        if (menu == null)
        {
            return;
        }

        menu.EndMouseDrag();
    }

    /// <summary>
    /// when player drops on this
    /// </summary>
    /// <param name="eventData"></param>
    public void OnDrop(PointerEventData eventData)
    {
        if (menu == null)
        {
            return;
        }

        menu.DropOnSlot(this);
    }


    /// <summary>
    /// sets the sprite in this slot
    /// </summary>
    /// <param name="scriptable"></param>
    protected void SetDisplayedSprite(BaseUIMovableScriptable scriptable)
    {
        if (slotVisual == null)
        {
            slotVisual = GetComponent<SlotVisual>();
        }

        slotVisual.SetSprite(scriptable);
    }
}
