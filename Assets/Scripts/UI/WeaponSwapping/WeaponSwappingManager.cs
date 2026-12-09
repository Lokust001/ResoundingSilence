/*
* Author: Tyler
* Contributors:
* Last Modified: 11/6/2026
* Summary: Controls the UI menu for weapon swapping
* To Do:   N/A
*/

using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponSwappingManager : MenuBase
{
    private RectTransform sliderRectTrans => weaponSelectionSlider.transform as RectTransform;

    [SerializeField]
    private Image weaponSelectionSlider;

    [SerializeField]
    private TMP_Text newWeaponText;

    [SerializeField]
    private List<SelectableBase> weaponSelectButtons;
    private Vector2 defaultWeaponSelectPos;

    private bool initialized;

    private Sequence sliderMoveTween;

    [SerializeField]
    private float sliderMoveDuration;

    private bool firstMove = true;

    /// <summary>
    /// sets the text on the buttons when the menu opens
    /// </summary>
    protected override void MenuOpenedSucessfully()
    {
        base.MenuOpenedSucessfully();

        if (!initialized)
        {
            initialized = true;
            defaultWeaponSelectPos = sliderRectTrans.position;
        }

        for (int i = 0; i < MidRunDataManager.Instance.equippedWeapons.Count; i++)
        {
            if (MidRunDataManager.Instance.equippedWeapons[i] != null)
            {
                weaponSelectButtons[i].GetComponentInChildren<TMP_Text>().text = MidRunDataManager.Instance.equippedWeapons[i].WeaponName;
            }
        }

        newWeaponText.text = MidRunDataManager.Instance.weaponSwappingContainer != null 
            ? MidRunDataManager.Instance.weaponSwappingContainer.weapon.WeaponName : string.Empty;
    }

    /// <summary>
    /// moves the middle bar
    /// </summary>
    /// <param name="select"></param>
    public void SelectableSelected(SelectableBase select)
    {
        if (firstMove)
        {
            firstMove = false;
            return;
        }

        sliderMoveTween?.Kill();

        sliderMoveTween = DOTween.Sequence();

        sliderMoveTween.SetUpdate(true);

        sliderMoveTween.Append(sliderRectTrans.DOMove(
            new Vector2(select.transform.position.x, defaultWeaponSelectPos.y), sliderMoveDuration)).SetEase(Ease.OutCubic);

        sliderMoveTween.OnComplete(() =>
        {
            sliderMoveTween = null;
        });
    }

    /// <summary>
    /// closes the menu
    /// </summary>
    protected override void MenuClosedSucessfully()
    {
        base.MenuClosedSucessfully();

        firstMove = true;
        sliderMoveTween?.Kill();
        MidRunDataManager.Instance.weaponSwappingContainer = null;
        weaponSelectionSlider.transform.position = defaultWeaponSelectPos;

    }

    /// <summary>
    /// Triggers when a weapon is selected - tries to equip it
    /// </summary>
    /// <param name="i"></param>
    public void SelectWeapon(int i)
    {
        MidRunDataManager.Instance.weaponSwappingContainer.ReplaceDroppedWeapon(i);
        CloseMenu();
    }

    protected override void SetUpPublicEvents()
    {
        base.SetUpPublicEvents();
        InputPublicEvents.UIMenuInteract += CloseMenu;
    }

    protected override void TearDownPublicEvents()
    {
        base.TearDownPublicEvents();
        InputPublicEvents.UIMenuInteract -= CloseMenu;
    }
}
