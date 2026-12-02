using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;



public abstract class SelectableBase : MonoBehaviour,
    ISelectable,
    IPointerEnterHandler,
    IPointerClickHandler
{

    [Header("Nav Overrides")]
    [SerializeField] private SelectableBase upSelect;
    [SerializeField] private SelectableBase downSelect;
    [SerializeField] private SelectableBase leftSelect;
    [SerializeField] private SelectableBase rightSelect;

    public RectTransform rectTrans => transform as RectTransform;

    public bool CanSelectThis => isActiveAndEnabled && !ForceTurnOffSelection;

    protected MenuBase MenuOwner {get; private set;}

    protected bool ForceTurnOffSelection = false;

    public abstract void OnDeselect();

    public abstract void OnSelect();

    public abstract void OnSubmit();

    protected virtual void Awake()
    {
        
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

    public virtual void OnPointerClick(PointerEventData eventData)
    {
        if (!CanSelectThis || MenuOwner == null)
        {
            return;
        }

        if (MenuOwner.IsActive)
        {
            MenuOwner.SetSelection(this);
            OnSubmit();
        }
    }

    public ISelectable GetNavOverride(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            return dir.x > 0 ? rightSelect : leftSelect;
        }

        return dir.y > 0 ? upSelect : downSelect;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!CanSelectThis || MenuOwner == null)
        {
            return;
        }

        if (!InputManager.Instance.ControllerIsEnabled)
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

    public virtual void SetDownTarget(SelectableBase baseSel)
    {
        downSelect = baseSel;
    }

    public virtual void SetUpTarget(SelectableBase baseSel)
    {
        upSelect = baseSel;
    }

    public virtual void SetLeftTarget(SelectableBase baseSel)
    {
        leftSelect = baseSel;
    }

    public virtual void SetRightTarget(SelectableBase baseSel)
    {
        rightSelect = baseSel;
    }
}
