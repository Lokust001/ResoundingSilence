using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GenericButtonAnimations))]
public class UpgradeTarotCardBehavior : SelectableBase
{
    private GenericButtonAnimations animator;

    private TarotScriptable tarotData;

    private Image visualRoot;

    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<GenericButtonAnimations>();
        visualRoot = GetComponent<Image>();
    }

    public void SetTarotData(TarotScriptable tarotData)
    {
        this.tarotData = tarotData;


        visualRoot.enabled = tarotData != null;
        visualRoot.sprite = tarotData != null ? tarotData.sprite : null;
        ForceTurnOffSelection = tarotData == null;
    }

    public override void OnDeselect()
    {
        animator.DeSelect();
    }

    public override void OnSelect()
    {
        animator.Select();
        UIPublicEvents.RequestTooltip?.Invoke(tarotData);
    }

    public override void OnSubmit()
    {
        
    }
}
