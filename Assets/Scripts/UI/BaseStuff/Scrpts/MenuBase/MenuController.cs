using DG.Tweening;
using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    private readonly List<ISelectable> selectables = new();

    public ISelectable CurrentSelection { get; private set; }

    public bool IsActive {  get; private set; }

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

    public void TurnOnMenu(bool active)
    {
        IsActive = active;

        if (!active)
        {
            CurrentSelection.OnDeselect();
            CurrentSelection = null;

            InputHandler.Navigating -= Navigate;
            InputHandler.Submit -= Submit;
            return;
        }

        InputHandler.Navigating += Navigate;
        InputHandler.Submit += Submit;

        RefreshSelection();
    }

    public void RefreshSelection()
    {
        CleanUpSelList();

        if (CurrentSelection == null || !CurrentSelection.CanSelectThis)
        {
            SelectFirstAvailableSelectable();
        }
        else
        {
            CurrentSelection.OnSelect();
        }
    }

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
    }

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

    public void Navigate(Vector2 dir)
    {
        if (!IsActive || CurrentSelection == null)
        {
            return;
        }

        ISelectable target = FindNextSelectable(dir);

        if (target != null)
        {
            SetSelection(target);
        }
    }

    private void SelectFirstAvailableSelectable()
    {
        CleanUpSelList();

        foreach (ISelectable selectable in selectables)
        {
            if (selectable != null && selectable.CanSelectThis)
            {
                SetSelection(selectable);
                return;
            }
        }
    }

    private ISelectable FindNextSelectable(Vector2 dir)
    {
        CleanUpSelList();

        ISelectable retSel = null;
        float closestSelScore = float.MaxValue;

        Vector2 startPos = CurrentSelection.rectTrans.position;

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

    private void CleanUpSelList()
    {
        selectables.RemoveAll(x => x == null || !CheckIfUnityOBJDestroyed(x));
    }

    private bool CheckIfUnityOBJDestroyed(ISelectable selectable)
    {
        if (selectable is Object unityObj)
        {
            return unityObj != null;
        }
        return true;
    }
}
