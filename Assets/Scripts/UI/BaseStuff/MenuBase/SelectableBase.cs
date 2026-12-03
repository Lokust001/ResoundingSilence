/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: base monobehavior for every type of button in the game.
* To Do:   N/A
*/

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

    protected MenuBase MenuOwner { get; private set; }

    protected bool ForceTurnOffSelection = false;

    public abstract void OnDeselect();

    public abstract void OnSelect();

    public abstract void OnSubmit();

    /// <summary>
    /// initializes
    /// </summary>

    protected virtual void Awake()
    {

        FindNewOwner();
    }

    /// <summary>
    /// when if it leaves the menu, reregister
    /// </summary>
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

    /// <summary>
    /// registers
    /// </summary>
    protected virtual void OnEnable()
    {
        FindNewOwner();

        if (MenuOwner != null)
        {
            MenuOwner.Register(this);
        }
    }

    /// <summary>
    /// deregisters
    /// </summary>
    protected virtual void OnDisable()
    {
        if (MenuOwner != null)
        {
            MenuOwner.DeRegister(this);
        }
    }

    /// <summary>
    /// handle clicking on
    /// </summary>
    /// <param name="eventData"></param>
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

    /// <summary>
    /// if it has an override, override
    /// </summary>
    /// <param name="dir"></param>
    /// <returns></returns>
    public ISelectable GetNavOverride(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            return dir.x > 0 ? rightSelect : leftSelect;
        }

        return dir.y > 0 ? upSelect : downSelect;
    }

    /// <summary>
    /// handle pointer enter
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!CanSelectThis || MenuOwner == null)
        {
            return;
        }

        if (MenuOwner.IsActive)
        {
            MenuOwner.SetSelection(this);
        }
    }

    /// <summary>
    /// finds the menu this is in
    /// </summary>
    private void FindNewOwner()
    {
        MenuOwner = GetComponentInParent<MenuBase>();
    }


    /// <summary>
    /// sets the down override
    /// </summary>
    /// <param name="baseSel"></param>
    public virtual void SetDownTarget(SelectableBase baseSel)
    {
        downSelect = baseSel;
    }

    /// <summary>
    /// sets the up override
    /// </summary>
    /// <param name="baseSel"></param>
    public virtual void SetUpTarget(SelectableBase baseSel)
    {
        upSelect = baseSel;
    }

    /// <summary>
    /// sets the left override
    /// </summary>
    /// <param name="baseSel"></param>
    public virtual void SetLeftTarget(SelectableBase baseSel)
    {
        leftSelect = baseSel;
    }

    /// <summary>
    /// sets the right override
    /// </summary>
    /// <param name="baseSel"></param>
    public virtual void SetRightTarget(SelectableBase baseSel)
    {
        rightSelect = baseSel;
    }
}
