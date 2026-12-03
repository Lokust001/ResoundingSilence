/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: This is the base of all of the UI menus in the game.
* To Do:   N/A
*/

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuBase : MonoBehaviour
{
    [SerializeField]
    protected UiMenuType menuType;

    public UiMenuType GetThisMenuType => menuType;

    private readonly List<ISelectable> selectables = new();

    public ISelectable CurrentSelection { get; private set; }

    public bool IsActive { get; private set; }

    protected ISelectable defaultSelectable = null;

    [SerializeField]
    [Range(0f, 180f)]
    private float SelectionConeAngle = 45f;

    /// <summary>
    /// Tells the controller service that this menu opened
    /// </summary>
    protected virtual void MenuOpenedSucessfully()
    {

    }

    /// <summary>
    /// triggers when the menu actually closes
    /// </summary>
    protected virtual void MenuClosedSucessfully()
    {
        TearDownPublicEvents();
    }

    /// <summary>
    /// subscribes to all public events not related to initialization.
    /// </summary>
    protected virtual void SetUpPublicEvents()
    {
        InputPublicEvents.Navigating += Navigate;
        InputPublicEvents.Submit += Submit;
        InputPublicEvents.Cancel += Cancel;
    }

    /// <summary>
    /// unsubscribes form all public events not related to initialization
    /// </summary>
    protected virtual void TearDownPublicEvents()
    {
        InputPublicEvents.Navigating -= Navigate;
        InputPublicEvents.Cancel -= Cancel;
        InputPublicEvents.Submit -= Submit;
    }

    /// <summary>
    /// unsubscribes from all public events.
    /// </summary>
    protected virtual void OnDestroy()
    {
        TearDownPublicEvents();
    }

    /// <summary>
    /// Registers a new selectable object to this menu
    /// </summary>
    /// <param name="selectable"></param>
    public void Register(ISelectable selectable)
    {
        if (selectable == null)
        {
            return;
        }

        if (!selectables.Contains(selectable))
        {
            selectables.Add(selectable);
        }

        if (IsActive && CurrentSelection == null)
        {
            SetSelection(selectable);
        }
    }

    /// <summary>
    /// removes a selectable object from this menu
    /// </summary>
    /// <param name="selectable"></param>
    public void DeRegister(ISelectable selectable)
    {
        selectables.Remove(selectable);

        if (CurrentSelection != selectable)
        {
            return;
        }

        CurrentSelection.OnDeselect();
        CurrentSelection = null;

        SelectFirstAvailableSelectable();
    }

    /// <summary>
    /// Enables/disables the menu
    /// </summary>
    /// <param name="active"></param>
    public void TurnOnMenu(bool active)
    {
        IsActive = active;

        if (!active)
        {

            CurrentSelection?.OnDeselect();
            CurrentSelection = null;

            TearDownPublicEvents();
            MenuClosedSucessfully();
            return;
        }

        SetUpPublicEvents();
        MenuOpenedSucessfully();
        RefreshSelection();
    }

    /// <summary>
    /// Refreshes the object this menu is selecting
    /// </summary>
    public void RefreshSelection()
    {
        if (CurrentSelection == null || !CurrentSelection.CanSelectThis)
        {
            SelectFirstAvailableSelectable();
        }
        else
        {
            CurrentSelection?.OnSelect();
        }
    }

    /// <summary>
    /// sets the currently selected object
    /// </summary>
    /// <param name="selectable"></param>
    public void SetSelection(ISelectable selectable)
    {
        if (!IsActive)
        {
            return;
        }

        if (selectable != null && !selectable.CanSelectThis)
        {
            return;
        }

        if (CurrentSelection == selectable)
        {
            return;
        }

        CurrentSelection?.OnDeselect();

        CurrentSelection = selectable;

        CurrentSelection?.OnSelect();

        ScrollIfInScroll(selectable);
    }

    /// <summary>
    /// triggers submit on the selected button
    /// </summary>
    public void Submit()
    {
        if (!IsActive || CurrentSelection == null)
        {
            return;
        }

        if (CurrentSelection.CanSelectThis)
        {
            CurrentSelection.OnSubmit();
        }
    }

    /// <summary>
    /// moves the current selected object based on the given dir
    /// </summary>
    /// <param name="dir"></param>
    public void Navigate(Vector2 dir)
    {
        if (!IsActive || CurrentSelection == null)
        {
            return;
        }

        if (CurrentSelection is INavigationHandler navHandler)
        {
            if (navHandler.HandleNavigation(dir))
            {
                return;
            }
        }

        if (CurrentSelection is SelectableBase selBase)
        {
            ISelectable overrideTarget = selBase.GetNavOverride(dir);

            if (overrideTarget != null)
            {

                if (overrideTarget.CanSelectThis)
                {
                    SetSelection(overrideTarget);
                    return;
                }
                
            }
        }

        ISelectable target = FindNextSelectable(dir);

        if (target != null)
        {
            SetSelection(target);
        }
    }

    /// <summary>
    /// Selects the first selectable in the list
    /// </summary>
    private void SelectFirstAvailableSelectable()
    {
        CleanUpSelList();

        if (defaultSelectable != null && defaultSelectable.CanSelectThis)
        {
            SetSelection(defaultSelectable);
            return;
        }

        foreach (ISelectable selectable in selectables)
        {
            if (selectable != null && selectable.CanSelectThis)
            {
                SetSelection(selectable);
                return;
            }
        }
    }

    /// <summary>
    /// finds the next selectable in the selectable list with the given dir
    /// </summary>
    /// <param name="dir"></param>
    /// <returns></returns>
    private ISelectable FindNextSelectable(Vector2 dir)
    {
        CleanUpSelList();

        ISelectable retSel = null;
        float closestSelScore = float.MaxValue;

        Vector2 startPos = CurrentSelection.rectTrans.position;

        //unsure if needed
        dir.Normalize();

        bool isLeaningHorizontal = Mathf.Abs(dir.x) > Mathf.Abs(dir.y);

        foreach (ISelectable selectable in selectables)
        {
            if (selectable == null ||
                selectable == CurrentSelection ||
                !selectable.CanSelectThis)
            {
                continue;
            }

            Vector2 diff = (Vector2)selectable.rectTrans.position - startPos;

            if (Vector2.Dot(dir, diff) <= 0)
            {
                continue;
            }

            float angle = Vector2.Angle(dir, diff);

            if (angle > SelectionConeAngle)
            {
                continue;
            }

            float primaryCalc;
            float secondaryCalc;

            if (isLeaningHorizontal)
            {
                primaryCalc = diff.x * Mathf.Sign(dir.x);
                secondaryCalc = Mathf.Abs(diff.y);
            }

            else
            {
                primaryCalc = diff.y * Mathf.Sign(dir.y);
                secondaryCalc = Mathf.Abs(diff.x);
            }

            if (primaryCalc <= 0)
            {
                continue;
            }

            float currentSelScore = primaryCalc + secondaryCalc * 2f;

            if (currentSelScore < closestSelScore)
            {
                closestSelScore = currentSelScore;
                retSel = selectable;
            }
        }
    

        return retSel;
    }

    /// <summary>
    /// removes all nulls and unity destroyed objects from the selectables list
    /// </summary>
    private void CleanUpSelList()
    {
        selectables.RemoveAll(x => x == null || !CheckIfUnityOBJDestroyed(x));
    }


    /// <summary>
    /// checks if the given object has been destroyed
    /// </summary>
    /// <param name="selectable"></param>
    /// <returns></returns>
    private bool CheckIfUnityOBJDestroyed(ISelectable selectable)
    {
        if (selectable is Object unityObj)
        {
            return unityObj != null;
        }
        return true;
    }

    /// <summary>
    /// closes the menu
    /// </summary>
    public virtual void CloseMenu()
    {
        UIPublicEvents.CurrentMenuClosed?.Invoke();
    }

    /// <summary>
    /// if selectable is in a scroll view, ensure its visible
    /// </summary>
    /// <param name="selectable"></param>
    private void ScrollIfInScroll(ISelectable selectable)
    {
        if (selectable is not SelectableBase selBase)
        {
            return;
        }

        ScrollRect selScrollRect = selBase.GetComponentInParent<ScrollRect>();

        if (selScrollRect == null)
        {
            return;
        }

        RectTransform content = selScrollRect.content;
        RectTransform scrollRectTrans = selScrollRect.transform as RectTransform;

        content.anchoredPosition = UtilityFunctions.GetNewScrollRectAnchoredPos(
            scrollRectTrans,
            selBase.transform as RectTransform,
            content
            );
    }

    /// <summary>
    /// Sends a cancel event if the selectable can cancel
    /// </summary>
    private void Cancel()
    {
        if (!IsActive || CurrentSelection == null)
        {
            return;
        }

        if (CurrentSelection is ICancelable cancelable)
        {
            cancelable.HandleCancel();
        }
    }
}
