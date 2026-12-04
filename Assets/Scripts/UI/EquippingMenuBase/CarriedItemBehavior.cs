/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: controls the visual effects of the item the players holding.
* To Do:   N/A
*/

using UnityEngine;
using UnityEngine.UI;

public class CarriedItemBehavior : MonoBehaviour
{
    private Canvas canvas;

    private RectTransform canvasRect;

    [SerializeField]
    private RectTransform visualRoot;

    [SerializeField]
    private Image itemIcon;

    [SerializeField]
    private bool CenterFollowingForController;

    /// <summary>
    /// refs
    /// </summary>
    private void Awake()
    {
        SetCanvasRefs();


        Hide();
    }

    /// <summary>
    /// sets the canvas properly
    /// </summary>
    private void SetCanvasRefs()
    {
        if (UIManager.Instance == null)
        {
            return;
        }

        canvas = UIManager.Instance.GetMainCanvas();

        if (canvas != null)
        {
            canvasRect = canvas.transform as RectTransform;
        }

        if (itemIcon != null)
        {
            itemIcon.raycastTarget = false;
        }
    }


    /// <summary>
    /// shows the carried item
    /// </summary>
    /// <param name="transfer"></param>
    /// <param name="target"></param>
    public void Show(ItemTransfer transfer, RectTransform target)
    {
        if (!transfer.IsValid || itemIcon == null || visualRoot == null || transfer.scriptable == null)
        {
            return;
        }

        itemIcon.sprite = transfer.scriptable.UIIcon;
        itemIcon.enabled = itemIcon != null;

        visualRoot.gameObject.SetActive(true);

        if (InputManager.Instance.ControllerIsEnabled)
        {
            MoveTo(target);
        }
        else
        {
            MoveTo(target.position);
        }
        
    }

    /// <summary>
    /// moves to the given position
    /// </summary>
    /// <param name="screenPos"></param>
    public void MoveTo(Vector2 screenPos)
    {
        if (canvasRect == null)
        {
            return;
        }

        Camera cam = MainCameraManager.Instance.camInstance;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, null, out Vector2 localPos))
        {
            visualRoot.anchoredPosition = localPos;
        }
    }

    /// <summary>
    /// moves to the rect trans. can be either center or top right
    /// </summary>
    /// <param name="target"></param>
    public void MoveTo(RectTransform target)
    {
        if (canvasRect == null)
        {
            return;
        }

        Vector3 targetPos = target.position;

        if (CenterFollowingForController)
        {
            targetPos = target.TransformPoint(new Vector3(target.rect.width * target.pivot.x,
                                                               target.rect.height * (1f - target.pivot.y),
                                                               0f));
        }

        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(null, targetPos );

        MoveTo(screenPos);
    }

    /// <summary>
    /// hides the carried item
    /// </summary>
    public void Hide()
    {
        if (visualRoot != null)
        {
            visualRoot.gameObject.SetActive(false);
        }
    }
}
