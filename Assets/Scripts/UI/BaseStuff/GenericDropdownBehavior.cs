/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: controls dropdowns within the menus.
* To Do:   N/A
*/

using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(TMP_Dropdown))]
public class GenericDropdownBehavior : SelectableBase, INavigationHandler, ICancelable
{
    private TMP_Dropdown dropdown;

    private GenericButtonAnimations animator;

    int originalValue;

    /// <summary>
    /// refs
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        dropdown = GetComponent<TMP_Dropdown>();
        animator = GetComponent<GenericButtonAnimations>();
    }

    /// <summary>
    /// tells anim to select
    /// </summary>
    public override void OnSelect()
    {
        animator.Select();
    }

    /// <summary>
    /// deselects the menu
    /// </summary>
    public override void OnDeselect()
    {

        if (dropdown.IsExpanded)
        {
            dropdown.Hide();
        }

        animator.DeSelect();
    }

    /// <summary>
    /// either opens the dropdown or confirms a new choice
    /// </summary>
    public override void OnSubmit()
    {
        if (!dropdown.IsExpanded)
        {
            OpenDropdown();
            return;
        }

        GameObject selectedObject =
            EventSystem.current.currentSelectedGameObject;

        if (selectedObject == null ||
            selectedObject == dropdown.gameObject)
        {
            return;
        }

        BaseEventData eventData = new BaseEventData(EventSystem.current);

        ExecuteEvents.Execute(
            selectedObject,
            eventData,
            ExecuteEvents.submitHandler
        );
    }

    /// <summary>
    /// handles navigation within the dropdown
    /// </summary>
    /// <param name="dir"></param>
    /// <returns></returns>
    public bool HandleNavigation(Vector2 dir)
    {
        if (!dropdown.IsExpanded)
        {
            return false;
        }

        GameObject selectedObject =
            EventSystem.current.currentSelectedGameObject;

        if (selectedObject == null ||
            selectedObject == dropdown.gameObject)
        {
            return true;
        }

        AxisEventData eventData = new AxisEventData(EventSystem.current);

        eventData.moveVector = dir.normalized;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            eventData.moveDir = dir.x > 0
                ? MoveDirection.Right
                : MoveDirection.Left;
        }
        else
        {
            eventData.moveDir = dir.y > 0
                ? MoveDirection.Up
                : MoveDirection.Down;
        }

        ExecuteEvents.Execute(
            selectedObject,
            eventData,
            ExecuteEvents.moveHandler
        );



        KeepSelOptionVisible();


        return true;
    }

    /// <summary>
    /// closes the dropdown
    /// </summary>
    protected override void OnDisable()
    {
        if (dropdown != null && dropdown.IsExpanded)
        {
            HandleCancel();
        }

        base.OnDisable();
    }

    /// <summary>
    /// doesnt trigger submit on click
    /// </summary>
    /// <param name="eventData"></param>
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (!CanSelectThis || MenuOwner == null)
            return;

        if (MenuOwner.IsActive)
        {
            MenuOwner.SetSelection(this);
        }
    }

    /// <summary>
    /// keeps the option in the dropdown working
    /// </summary>
    private void KeepSelOptionVisible()
    {
        ScrollRect dropScroll = dropdown.GetComponentInChildren<ScrollRect>();

        if (dropScroll == null ||
        EventSystem.current == null)
        {
            return;
        }

        GameObject selectedObject =
            EventSystem.current.currentSelectedGameObject;

        if (selectedObject == null ||
            selectedObject == dropdown.gameObject)
        {
            return;
        }

        //utilfuncs.updattescrollrectpos wasnt woorking for whatever reason. it kept going backwards. new scroll algo ;-;
        RectTransform selectedRect =
            selectedObject.transform as RectTransform;

        RectTransform viewport = dropScroll.viewport;
        RectTransform content = dropScroll.content;

        if (selectedRect == null || viewport == null || content == null)
            return;

        Canvas.ForceUpdateCanvases();

        Bounds viewportBounds = new Bounds(
            viewport.rect.center,
            viewport.rect.size
        );

        Bounds optionBounds =
            RectTransformUtility.CalculateRelativeRectTransformBounds(
                viewport,
                selectedRect
            );

        Vector2 adjustment = Vector2.zero;

        // Option is below the visible area.
        if (optionBounds.min.y < viewportBounds.min.y)
        {
            adjustment.y = viewportBounds.min.y - optionBounds.min.y;
        }

        // Option is above the visible area.
        else if (optionBounds.max.y > viewportBounds.max.y)
        {
            adjustment.y = viewportBounds.max.y - optionBounds.max.y;
        }

        if (adjustment != Vector2.zero)
        {
            dropScroll.StopMovement();
            content.anchoredPosition += adjustment;
        }
    }

    /// <summary>
    /// closes the dropdown
    /// </summary>
    /// <returns></returns>
    public bool HandleCancel()
    {
        if (!dropdown.IsExpanded)
        {
            return false;
        }

        dropdown.Hide();

        dropdown.SetValueWithoutNotify(originalValue);

        return true;
    }

    /// <summary>
    /// opens the dropdown
    /// </summary>
    private void OpenDropdown()
    {
        originalValue = dropdown.value;
        dropdown.Show();
    }
}
