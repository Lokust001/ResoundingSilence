using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(GenericButtonAnimations))]
public abstract class HolderSlot : SelectableBase, IDragHandler, IBeginDragHandler, IEndDragHandler, IDropHandler
{
    protected EquippingBaseMenu menu;

    protected SlotVisual slotVisual;

    private GenericButtonAnimations animator;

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


    public override void OnSubmit()
    {
        if (menu != null)
        {
            menu.HandleSlotSubmit(this);
            animator.Submit();
        }
    }

    public override void OnSelect()
    {
        animator.Select();

        if (menu != null)
        {
            menu.HandleSlotSelection(this);
        }
    }

    public override void OnDeselect()
    {
        animator.DeSelect();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (MenuOwner == null || !MenuOwner.IsActive)
        {
            return;
        }

        InputHandler.SetCurrentControlMode(CurrentControlMode.Mouse);

        if (menu == null)
        {
            return;
        }

        menu.BeginMouseDrag(this, eventData.position);
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (menu == null)
        {
            return;
        }

        menu.UpdateMouseDrag(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (menu == null)
        {
            return;
        }

        menu.EndMouseDrag();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (menu == null)
        {
            return;
        }

        menu.DropOnSlot(this);
    }

    protected void SetDisplayedSprite(BaseUIMovableScriptable scriptable)
    {
        if (slotVisual == null)
        {
            slotVisual = GetComponent<SlotVisual>();
        }

        slotVisual.SetSprite(scriptable);
    }
}
