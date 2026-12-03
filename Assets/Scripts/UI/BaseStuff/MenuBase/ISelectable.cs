/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: interface for selecting objects in the ui.
* To Do:   N/A
*/

using UnityEngine;

public interface ISelectable
{
    RectTransform rectTrans { get; }

    bool CanSelectThis {  get; }

    void OnSelect();
    void OnDeselect();
    void OnSubmit();
}
