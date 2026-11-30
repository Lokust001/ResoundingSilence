using UnityEngine;
using UnityEngine.UI;

public class GenericMenuButton : SelectableBase
{

    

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
    }
}
