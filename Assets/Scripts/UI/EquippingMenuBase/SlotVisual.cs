/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: handles the visual effects of any slot.
* To Do:   N/A
*/

using UnityEngine;
using UnityEngine.UI;

public class SlotVisual : MonoBehaviour
{
    [SerializeField]
    private Image itemImage;

    /// <summary>
    /// sets the sprite in the slot
    /// </summary>
    /// <param name="scriptable"></param>
    public void SetSprite(BaseUIMovableScriptable scriptable)
    {
        if (scriptable == null)
        {
            itemImage.enabled = false;
            return;
        }

        if (itemImage != null)
        {
            itemImage.sprite = scriptable.UIIcon;
            itemImage.enabled = scriptable.UIIcon != null;
        }
    }
}
