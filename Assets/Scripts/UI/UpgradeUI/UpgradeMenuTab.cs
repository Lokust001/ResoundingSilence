using UnityEngine;
using UnityEngine.UI;

public class UpgradeMenuTab : GenericMenuButton
{
    [SerializeField]
    private Image highlight;

    [SerializeField]
    private Image visualRoot;

    public void SetTabStatus(bool enabled)
    {
        highlight.enabled = !enabled;
    }

    public void UpdateSprite(Sprite sprite)
    {
        visualRoot.sprite = sprite;
    }
}
