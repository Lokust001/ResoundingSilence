using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(GenericButtonAnimations))]
public class GenericMenuButton : SelectableBase
{
    protected GenericButtonAnimations animator { get; private set; }

    public UnityEvent OnSubmitEvent;

    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<GenericButtonAnimations>();
    }

    public override void OnDeselect()
    {
        animator.DeSelect();
    }

    public override void OnSelect()
    {
        animator.Select();
    }

    public override void OnSubmit()
    {
        animator.Submit();
        OnSubmitEvent?.Invoke();
    }
}
