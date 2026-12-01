using UnityEngine;
using UnityEngine.UI;

public class SlotVisual : MonoBehaviour
{
    [SerializeField]
    private Image itemImage;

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
