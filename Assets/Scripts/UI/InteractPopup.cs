/*
* Author: Tyler
* Contributors: 
* Last Modified: 12/3/2026
* Summary: Controls the interact popup
* To Do:   N/A
*/

using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class InteractPopup : MonoBehaviour
{
    private Image img;

    [SerializeField]
    private Sprite ControllerSpr;

    [SerializeField]
    private Sprite ControllerPressedSpr;

    [SerializeField]
    private Sprite KBMPressedSpr;

    [SerializeField]
    private Sprite KBMSpr;

    [SerializeField]
    private float TimeBetweenSprSwaps = 0.5f;

    bool isPressed;

    private Coroutine sprSwapCoroutine;

    /// <summary>
    /// refs
    /// </summary>
    private void Awake()
    {
        img = GetComponent<Image>();

    }

    /// <summary>
    /// starts animating
    /// </summary>
    private void OnEnable()
    {
        InputPublicEvents.ControllerEnabled += SetCorrectSprite;
        InputPublicEvents.KeyboardMouseEnabled += SetCorrectSprite;
        transform.LookAt(MainCameraManager.Instance.camInstance.transform);
        transform.Rotate(new(0, 180, 0));
        sprSwapCoroutine = StartCoroutine(SprSwapCoroutine());
    }

    /// <summary>
    /// stops animating
    /// </summary>
    private void OnDisable()
    {
        InputPublicEvents.ControllerEnabled -= SetCorrectSprite;
        InputPublicEvents.KeyboardMouseEnabled -= SetCorrectSprite;

        if (sprSwapCoroutine != null)
        {
            StopCoroutine(sprSwapCoroutine);
            sprSwapCoroutine = null;
        }

        isPressed = false;
    }

    /// <summary>
    /// animation coroutine
    /// </summary>
    /// <returns></returns>
    private IEnumerator SprSwapCoroutine()
    {
        isPressed = false;
        SetCorrectSprite();

        while (true)
        {
            yield return new WaitForSeconds(TimeBetweenSprSwaps);

            isPressed = !isPressed;
            SetCorrectSprite();
        }
    }

    /// <summary>
    /// sprite swapping
    /// </summary>
    private void SetCorrectSprite()
    {
        if (InputManager.Instance.ControllerIsEnabled)
        {
            img.sprite = isPressed ? ControllerPressedSpr : ControllerSpr;
        }
        else
        {
            img.sprite = isPressed ? KBMPressedSpr : KBMSpr;
        }
    }
}
