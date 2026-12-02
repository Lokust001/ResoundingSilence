using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GenericButtonAnimations : MonoBehaviour
{
    private RectTransform animTarget;
    private Image img;


    [SerializeField]
    private Sprite defaultSprite;

    [SerializeField]
    private Sprite hoveredSprite;

    [SerializeField]
    private Image highlight;

    [Header("Selection")]
    [SerializeField]
    private float selectedScaleBonus = 1.08f;

    [SerializeField]
    private float selectionDuration = 0.12f;

    [SerializeField]
    private float highlightFadeDuration = 0.12f;

    [Header("Submit")]
    [SerializeField]
    private float punchStrength = 0.08f;

    [SerializeField]
    private float punchDuration = 0.2f;

    [SerializeField]
    private int punchVibrato = 8;

    [SerializeField]
    private float punchElasticity = 0.7f;

    private Vector3 originalScale;

    private Tween scaleTween;
    private Tween punchTween;

    private bool isSelected;

    private void Awake()
    {
        animTarget = transform as RectTransform;
        originalScale = animTarget.localScale;
        img = GetComponent<Image>();
    }

    public void Select()
    {
        KillAllTweens();

        isSelected = true;

        if (hoveredSprite != null)
        {
            img.sprite = hoveredSprite;
        }
        if (highlight != null)
        {
            highlight.enabled = true;
        }
        

        scaleTween = animTarget.DOScale(originalScale * selectedScaleBonus, selectionDuration).
            SetEase(Ease.OutBack).SetUpdate(true);

        
    }

    public void DeSelect()
    {
        KillAllTweens();

        isSelected = false;

        if (defaultSprite != null)
        {
            img.sprite = defaultSprite;
        }
        if (highlight != null)
        {
            highlight.enabled = false;
        }
        

        scaleTween = animTarget.DOScale(originalScale, selectionDuration).
            SetEase(Ease.OutQuad).SetUpdate(true);

        
    }

    public void Submit()
    {
        punchTween?.Kill();
        scaleTween?.Kill();

        Vector3 baseScale = originalScale * (isSelected  ? selectedScaleBonus : 1f);

        animTarget.localScale = baseScale;

        punchTween = animTarget.DOPunchScale(
            Vector3.one * punchStrength, punchDuration, punchVibrato, punchElasticity).SetUpdate(true);
    }

    private void OnDisable()
    {
        KillAllTweens();
        
        if (animTarget != null)
        {
            animTarget.localScale = originalScale;
        }
    }

    private void KillAllTweens()
    {
        scaleTween?.Kill();
        punchTween?.Kill();

        if (defaultSprite != null)
        {
            img.sprite = defaultSprite;
        }
        if (highlight != null)
        {
            highlight.enabled = false;
        }
    }
}
