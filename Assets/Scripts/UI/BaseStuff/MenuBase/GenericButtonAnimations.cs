/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: Handles all the basic ui aninmations.
* To Do:   N/A
*/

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

    /// <summary>
    /// sets refs
    /// </summary>
    private void Awake()
    {
        animTarget = transform as RectTransform;
        originalScale = animTarget.localScale;
        img = GetComponent<Image>();
    }

    /// <summary>
    /// Triggers all the onselect animations
    /// </summary>
    public void Select()
    {
        KillAllTweens();

        isSelected = true;

        //spriteswap
        if (hoveredSprite != null)
        {
            img.sprite = hoveredSprite;
        }

        //highlight
        if (highlight != null)
        {
            highlight.enabled = true;
        }

        //scale up
        scaleTween = animTarget.DOScale(originalScale * selectedScaleBonus, selectionDuration).
            SetEase(Ease.OutBack).SetUpdate(true);
    }

    /// <summary>
    /// triggers all the ondeselect animations
    /// </summary>
    public void DeSelect()
    {
        KillAllTweens();

        isSelected = false;

        //spriteswap
        if (defaultSprite != null)
        {
            img.sprite = defaultSprite;
        }

        //highlight
        if (highlight != null)
        {
            highlight.enabled = false;
        }
        
        //scale back
        scaleTween = animTarget.DOScale(originalScale, selectionDuration).
            SetEase(Ease.OutQuad).SetUpdate(true);
    }

    /// <summary>
    /// Triggers the submit animation
    /// </summary>
    public void Submit()
    {
        punchTween?.Kill();
        scaleTween?.Kill();

        Vector3 baseScale = originalScale * (isSelected  ? selectedScaleBonus : 1f);

        animTarget.localScale = baseScale;

        punchTween = animTarget.DOPunchScale(
            Vector3.one * punchStrength, punchDuration, punchVibrato, punchElasticity).SetUpdate(true);
    }

    /// <summary>
    /// undoes all animations
    /// </summary>
    private void OnDisable()
    {
        KillAllTweens();
        
        if (animTarget != null)
        {
            animTarget.localScale = originalScale;
        }
    }

    /// <summary>
    /// stops all current animation
    /// </summary>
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
