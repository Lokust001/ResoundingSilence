using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(GenericButtonAnimations))]
public class GenericMenuButton : SelectableBase
{
    protected GenericButtonAnimations animator { get; private set; }

    public UnityEvent OnSubmitEvent;

    public UnityEvent OnSelectEvent;

    public UnityEvent OnDeselectEvent;

    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<GenericButtonAnimations>();
    }

    public override void OnDeselect()
    {
        animator.DeSelect();
        OnDeselectEvent?.Invoke();
    }

    public override void OnSelect()
    {
        animator.Select();
        OnSelectEvent?.Invoke(); 
    }

    public override void OnSubmit()
    {
        animator.Submit();
        OnSubmitEvent?.Invoke();
    }
}
