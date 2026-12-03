/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: This handles all of the generic menu button function.
* To Do:   N/A
*/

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

    /// <summary>
    /// refs
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<GenericButtonAnimations>();
    }

    /// <summary>
    /// triggers button and tells the animator to deselect
    /// </summary>
    public override void OnDeselect()
    {
        animator.DeSelect();
        OnDeselectEvent?.Invoke();
    }

    /// <summary>
    /// triggers the buttons select
    /// </summary>
    public override void OnSelect()
    {
        animator.Select();
        OnSelectEvent?.Invoke(); 
    }

    /// <summary>
    /// triggers the buttons submit
    /// </summary>
    public override void OnSubmit()
    {
        animator.Submit();
        OnSubmitEvent?.Invoke();
    }
}
