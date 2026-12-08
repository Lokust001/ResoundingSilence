using NaughtyAttributes;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.RenderGraphModule;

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

    private void Awake()
    {
        objectRenderer = GetComponent<Renderer>();
        mpb = new();
        objectRenderer.GetPropertyBlock(mpb);
        rendererColor = mpb.HasColor(colorPropertyID) ? mpb.GetColor(colorPropertyID) : Color.white;
        currentOpacity = rendererColor.a;
    }

    [Button("Fade In")]
    public void FadeIn() 
    {
        if (currentFadeCoroutine != null)
            StopCoroutine(currentFadeCoroutine);
        StartCoroutine(ChangeOpacity(1.0f));
    }

    [Button("Fade Out")]
    public void FadeOut() 
    {
        if (currentFadeCoroutine != null)
            StopCoroutine(currentFadeCoroutine);
        StartCoroutine(ChangeOpacity(targetedFadedOpacity));
    }

    private IEnumerator ChangeOpacity(float opacityToBecome) 
    {

        float currTime = 0;
        while (currTime < fadeTime) 
        {
            SetOpacityVariables( Mathf.Lerp(currentOpacity, opacityToBecome, currTime / fadeTime) );
            yield return null;
            currTime += Time.deltaTime;
        }

        SetOpacityVariables(opacityToBecome);

    }

    private void SetOpacityVariables(float opacityToSet) 
    {
        rendererColor.a = currentOpacity = opacityToSet;
        mpb.SetColor(colorPropertyID, rendererColor);
        objectRenderer.SetPropertyBlock(mpb);
    }
}
