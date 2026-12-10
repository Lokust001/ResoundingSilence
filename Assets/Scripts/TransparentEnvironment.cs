/******************************************************************************
 * Author: Dalsten Yan
 * Contributors: 
 * Last Modified: 12/09/2026
 * Brief: Fades the material attached to this object in and out
 * TODO:
 * ***************************************************************************/
using NaughtyAttributes;
using System.Collections;
using UnityEngine;

public class TransparentEnvironment : MonoBehaviour
{
    private Renderer objectRenderer;
    private MaterialPropertyBlock mpb;
    private Color rendererColor;
    private static readonly int colorPropertyID = Shader.PropertyToID("_BaseColor");

    [SerializeField]
    private float fadeTime = 1.0f;

    [SerializeField]
    private float targetedFadedOpacity = 0.4f;

    private float currentOpacity;


    private Coroutine currentFadeCoroutine;

    /// <summary>
    /// Grab necessary components and set default values
    /// </summary>
    private void Awake()
    {
        objectRenderer = GetComponent<Renderer>();
        mpb = new();
        objectRenderer.GetPropertyBlock(mpb);
        rendererColor = mpb.HasColor(colorPropertyID) ? mpb.GetColor(colorPropertyID) : Color.white;
        currentOpacity = rendererColor.a;
    }

    /// <summary>
    /// Fades the object in to its normal alpha after being faded out
    /// </summary>
    public void FadeIn()
    {
        if (currentFadeCoroutine != null)
            StopCoroutine(currentFadeCoroutine);
        StartCoroutine(ChangeOpacity(1.0f));
    }

    /// <summary>
    /// Fades the object out in to its faded alpha after being at its normal alpha
    /// </summary>
    public void FadeOut()
    {
        if (currentFadeCoroutine != null)
            StopCoroutine(currentFadeCoroutine);
        StartCoroutine(ChangeOpacity(targetedFadedOpacity));
    }

    /// <summary>
    /// Coroutine that changes the opacity of the object over time
    /// </summary>
    /// <param name="opacityToBecome"></param>
    /// <returns></returns>
    private IEnumerator ChangeOpacity(float opacityToBecome)
    {

        float currTime = 0;
        while (currTime < fadeTime)
        {
            SetOpacityVariables(Mathf.Lerp(currentOpacity, opacityToBecome, currTime / fadeTime));
            yield return null;
            currTime += Time.deltaTime;
        }

        SetOpacityVariables(opacityToBecome);
        currentFadeCoroutine = null;

    }

    /// <summary>
    /// Helper function that sets all alpha-corresponding variables
    /// </summary>
    /// <param name="opacityToSet"></param>
    private void SetOpacityVariables(float opacityToSet)
    {
        rendererColor.a = currentOpacity = opacityToSet;
        mpb.SetColor(colorPropertyID, rendererColor);
        objectRenderer.SetPropertyBlock(mpb);
    }
}
