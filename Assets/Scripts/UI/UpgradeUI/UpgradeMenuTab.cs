/*
* Author: Tyler
* Contributors:
* Last Modified: 12/7/2026
* Summary: controls the tabs for the upgrade menu
* To Do:   N/A
*/

using UnityEngine;
using UnityEngine.UI;

public class UpgradeMenuTab : GenericMenuButton
{
    [SerializeField]
    private Image highlight;

    [SerializeField]
    private Image visualRoot;

    /// <summary>
    /// sets the tab's status
    /// </summary>
    /// <param name="enabled"></param>
    public void SetTabStatus(bool enabled)
    {
        highlight.enabled = !enabled;
    }

    /// <summary>
    /// updates the tab's sprite
    /// </summary>
    /// <param name="sprite"></param>
    public void UpdateSprite(Sprite sprite)
    {
        visualRoot.sprite = sprite;
    }
}
