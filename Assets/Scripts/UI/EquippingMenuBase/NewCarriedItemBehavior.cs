using UnityEngine;
using UnityEngine.UI;

public class NewCarriedItemBehavior : MonoBehaviour
{
    private Canvas canvas;

    private RectTransform canvasRect;

    [SerializeField]
    private RectTransform visualRoot;

    [SerializeField]
    private Image itemIcon;

    [SerializeField]
    private bool CenterFollowingForController;

    private void Awake()
    {
        canvas = UIManager.Instance.GetMainCanvas();

        if (canvas != null)
        {
            canvasRect = canvas.transform as RectTransform;
        }

        if (itemIcon != null)
        {
            itemIcon.raycastTarget = false;
        }
        

        Hide();
    }

    public void Show(ItemTransfer transfer, Vector2 screenPos)
    {
        if (!transfer.IsValid || itemIcon == null || visualRoot == null || transfer.scriptable == null)
        {
            return;
        }

        itemIcon.sprite = transfer.scriptable.UIIcon;
        itemIcon.enabled = itemIcon != null;

        visualRoot.gameObject.SetActive(true);

        MoveTo(screenPos);
    }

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

    public void Hide()
    {
        if (visualRoot != null)
        {
            visualRoot.gameObject.SetActive(false);
        }
    }
}
