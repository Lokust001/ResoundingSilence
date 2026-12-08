/*
* Author: Tyler
* Contributors:
* Last Modified: 11/18/2026
* Summary: Controls the banner that pops up when the player collects an item 
* To Do:   N/A
*/

using DG.Tweening;
using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class ItemCollectedBannerController : MenuBase
{
    [SerializeField]
    private string item = string.Empty;
    private readonly Queue<string> BannerQueue = new();

    [SerializeField]
    private TMP_Text bannerText;

    RectTransform trans;

    private Sequence movementTween;

    [SerializeField]
    private Vector2 targetPos;

    [SerializeField]
    private Vector2 originPos;

    [SerializeField]
    private float moveDuration;

    [SerializeField]
    private float waitDuration;

    /// <summary>
    /// refs
    /// </summary>
    private void Awake()
    {
        
        trans = GetComponent<RectTransform>();
        originPos = trans.anchoredPosition;
        movementTween = null;
        BannerQueue.Clear();
    }

    /// <summary>
    /// Updates the banner queue with the param. Triggers the banner to start moving.
    /// </summary>
    /// <param name="update"></param>
    [Button]
    private void UpdateBannerQueue(string update = "TestUpdate")
    {
        if (update == "TestUpdate")
        {
            update = item;
        }

        BannerQueue.Enqueue(update);
        if (movementTween == null)
        {
            StartBannerAnimPlaying();
        }
    }

    /// <summary>
    /// starts the banner moving
    /// </summary>
    private void StartBannerAnimPlaying()
    {
        UpdateBannerText(BannerQueue.Peek());

        movementTween = DOTween.Sequence();

        movementTween.SetUpdate(false);

        movementTween.Append(trans.DOAnchorPos(targetPos, moveDuration));

        movementTween.AppendInterval(waitDuration);

        movementTween.Append(trans.DOAnchorPos(originPos, moveDuration));

        movementTween.OnComplete(() =>
        {
            
            BannerAnimDonePlaying();
            
        });
    }

    /// <summary>
    /// triggers when the animation is done playing
    /// </summary>
    private void BannerAnimDonePlaying()
    {
        if (BannerQueue.Count > 0)
        {
            BannerQueue.Dequeue();
        }

        if (BannerQueue.Count > 0)
        {
            StartBannerAnimPlaying();
            return;
        }

        movementTween = null;
    }

    /// <summary>
    /// plays the anim clip if it was in the middle of one
    /// </summary>
    protected override void MenuOpenedSucessfully()
    {
        base.MenuOpenedSucessfully();

        if (movementTween != null)
        {
            movementTween.Play();
        }
    }

    /// <summary>
    /// public event subscription
    /// </summary>
    protected override void SetUpPublicEvents()
    {
        base.SetUpPublicEvents();
        UIPublicEvents.UpdateCollectionBanner += UpdateBannerQueue;
    }

    /// <summary>
    /// public event unsubscrtiption
    /// </summary>
    protected override void MenuClosedSucessfully()
    {
        base.MenuClosedSucessfully();
        UIPublicEvents.UpdateCollectionBanner -= UpdateBannerQueue;
        
        if (movementTween != null)
        {
            movementTween.Pause();
        }
    }

    /// <summary>
    /// updates the text on the banner
    /// </summary>
    /// <param name="s"></param>
    private void UpdateBannerText(string s)
    {
        bannerText.text = $"Collected item: {s}";
    }
}
