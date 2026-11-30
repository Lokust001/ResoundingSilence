using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SelectableAnimations))]

public abstract class SelectableBase : MonoBehaviour,
    ISelectable,
    IPointerEnterHandler,
    IPointerClickHandler
{
    public RectTransform rectTrans => transform as RectTransform;

    public bool CanSelectThis => isActiveAndEnabled;

    protected MenuBase MenuOwner {get; private set;}

    protected SelectableAnimations animator { get; private set;}

    public abstract void OnDeselect();

    public abstract void OnSelect();

    public abstract void OnSubmit();

    protected virtual void Awake()
    {
        animator = GetComponent<SelectableAnimations>();
        FindNewOwner();
    }

    protected virtual void OnTransformParentChanged()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        MenuOwner?.DeRegister(this);

        FindNewOwner();

        MenuOwner?.Register(this);
    }

    protected virtual void OnEnable()
    {
        FindNewOwner();

        if (MenuOwner != null)
        {
            MenuOwner.Register(this);
        }
    }

    protected virtual void OnDisable()
    {
        if (MenuOwner != null)
        {
            MenuOwner.DeRegister(this);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!CanSelectThis || MenuOwner == null)
        {
            return;
        }

        if (MenuOwner.IsActive)
        {
            InputHandler.SetCurrentControlMode(CurrentControlMode.Mouse);
            MenuOwner.SetSelection(this);
            OnSubmit();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!CanSelectThis || MenuOwner == null)
        {
            return;
        }

        if (InputHandler.CurrentMode != CurrentControlMode.Mouse)
        {
            return;
        }

        if (MenuOwner.IsActive)
        {
            MenuOwner.SetSelection(this);
        }
    }

    private void FindNewOwner()
    {
        MenuOwner = GetComponentInParent<MenuBase>();
    }
}
