using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
[RequireComponent(typeof(GenericButtonAnimations))]
public class GenericSliderBehavior : SelectableBase, INavigationHandler, ICancelable
{
    private Slider slider;

    private GenericButtonAnimations animator;

    private bool editingSlider;

    float originalValue;

    [Range(0f, 1f)]
    private float SliderValueChangePerTick = 0.05f;

    protected override void Awake()
    {
        base.Awake();
        slider = GetComponent<Slider>();
        animator = GetComponent<GenericButtonAnimations>();
    }

    public override void OnSelect()
    {
        animator.Select();
    }

    public override void OnDeselect()
    {
        animator.DeSelect();
    }

    public override void OnSubmit()
    {
        editingSlider = !editingSlider;
        if (editingSlider)
        {
            originalValue = slider.value;
        }
    }

    public bool HandleNavigation(Vector2 dir)
    {
        if (!editingSlider)
        {
            return false;
        }

        dir.Normalize();

        if (Mathf.Abs(dir.x) < Mathf.Abs(dir.y))
        {
            return true;
        }

        float min = slider.minValue;
        float max = slider.maxValue;

        if (max == 0)
        {
            throw new System.Exception($"Tried to divide by 0. Slider min:{min}. Slider max: {max}");
        }

        float increment = SliderValueChangePerTick * max;

        if (dir.x > 0)
        {
            float newValue = slider.value + increment;
            slider.value = Mathf.Min(max, newValue);
        }
        else
        {
            float newValue = slider.value - increment;
            slider.value = Mathf.Max(min, newValue);
        }

        return true;
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (!CanSelectThis || MenuOwner == null)
        {
            return;
        }

        if (MenuOwner.IsActive)
        {
            MenuOwner.SetSelection(this);
        }
    }

    public bool HandleCancel()
    {
        if (slider == null && editingSlider)
        {
            return false;
        }

        slider.value = originalValue;
        editingSlider = false;
        return true;
    }
}
