/*
* Author: Tyler
* Contributors:
* Last Modified: 11/6/2026
* Summary: Controls the UI menu for weapon swapping
* To Do:   N/A
*/

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WeaponSwappingManager : MenuBase
{
    [SerializeField]
    private Image weaponSelectionSlider;

    [SerializeField]
    private List<SelectableBase> weaponSelectButtons;

    private bool firstWeaponSelect = true;
    private Vector2 defaultWeaponSelectPos;

    private bool initialized;

    /// <summary>
    /// sets the text on the buttons when the menu opens
    /// </summary>
    protected override void MenuOpenedSucessfully()
    {
        base.MenuOpenedSucessfully();

        if (!initialized)
        {
            initialized = true;
            firstWeaponSelect = true;
            defaultWeaponSelectPos = weaponSelectionSlider.transform.position;
            weaponSelectionSlider.gameObject.SetActive(false);
        }
        
        for (int i = 0; i < MidRunDataManager.Instance.equippedWeapons.Count; i++)
        {
            if (MidRunDataManager.Instance.equippedWeapons[i] != null)
            {
                weaponSelectButtons[i].GetComponentInChildren<TMP_Text>().text = MidRunDataManager.Instance.equippedWeapons[i].WeaponName;
            }
        }
    }

    /// <summary>
    /// moves the middle bar
    /// </summary>
    /// <param name="select"></param>
    public void SelectableSelected(SelectableBase select)
    {
        weaponSelectionSlider.transform.position = new Vector2(select.transform.position.x, defaultWeaponSelectPos.y);
    }

    /// <summary>
    /// closes the menu
    /// </summary>
    protected override void MenuClosedSucessfully()
    {
        base.MenuClosedSucessfully();
        if (firstWeaponSelect)
        {
            firstWeaponSelect = false;
            weaponSelectionSlider.gameObject.SetActive(true);
        }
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
}
