using UnityEngine;

public interface ISelectable
{
    RectTransform rectTrans { get; }

    bool CanSelectThis {  get; }

    void OnSelect();
    void OnDeselect();
    void OnSubmit();
}
