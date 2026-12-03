/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: controls the tarot cards that live in the upgrade menu.
* To Do:   N/A
*/

using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GenericButtonAnimations))]
public class UpgradeTarotCardBehavior : SelectableBase
{
    private GenericButtonAnimations animator;

    private TarotScriptable tarotData;

    private Image visualRoot;

    /// <summary>
    /// refs
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<GenericButtonAnimations>();
        visualRoot = GetComponent<Image>();
    }

    /// <summary>
    /// sets the data in this tarot card
    /// </summary>
    /// <param name="tarotData"></param>
    public void SetTarotData(TarotScriptable tarotData)
    {
        this.tarotData = tarotData;


        visualRoot.enabled = tarotData != null;
        visualRoot.sprite = tarotData != null ? tarotData.sprite : null;
        ForceTurnOffSelection = tarotData == null;
    }

    /// <summary>
    /// deselects the animator
    /// </summary>
    public override void OnDeselect()
    {
        animator.DeSelect();
    }

    /// <summary>
    /// selects the animator
    /// </summary>
    public override void OnSelect()
    {
        animator.Select();
        UIPublicEvents.RequestTooltip?.Invoke(tarotData);
    }

    /// <summary>
    /// no feedback for submitting, cus submitting does nothing
    /// </summary>
    public override void OnSubmit()
    {
        
    }
}
