/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: controls the position of the recttransforms in it to force a staggered column layout.
* To Do:   N/A
*/

using UnityEngine;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine.UI;

public class StaggeredColumnInventoryLayout : MonoBehaviour
{
    [Header("Layout")]
    [SerializeField] private float columnSpacing = 160f;

    [SerializeField] private float rowSpacing = 110f;

    [SerializeField] private float secondColumnYOffset = 50f;

    [SerializeField] private float topPadding = 20f;

    [SerializeField] private float bottomPadding = 20f;

    [SerializeField]
    private RectTransform content;

    private readonly List<RectTransform> items = new();

    [SerializeField]
    private RectTransform testItem;

    /// <summary>
    /// refs
    /// </summary>
    private void Awake()
    {
        content = GetComponent<RectTransform>();
    }

    /// <summary>
    /// adds an item to the layout
    /// </summary>
    /// <param name="item"></param>
    [Button]
    public void AddItem(RectTransform item = null)
    {
        if (item == null)
        {
            item = Instantiate(testItem, content).GetComponent<RectTransform>();
        }

        items.Add(item);

        item.SetParent(content);

        RefreshLayout();
    }

    /// <summary>
    /// removes item from layout
    /// </summary>
    /// <param name="item"></param>
    public void RemoveItem(RectTransform item)
    {
        if (items.Remove(item))
        {
            RefreshLayout();
        }
    }

    /// <summary>
    /// refreshes the pos of the columns
    /// </summary>
    [Button]
    public void RefreshLayout()
    {
        int column1Count = (items.Count + 1) / 2;
        int column2Count = items.Count / 2;

        float xOffset = columnSpacing / 2f;

        for (int i = 0; i < items.Count; i++)
        {
            bool isColumn1 = i % 2 == 0;

            int row = i / 2;

            float x = isColumn1 ? -xOffset : xOffset;

            float offset = isColumn1 ? 0f : secondColumnYOffset;

            float y = -topPadding - offset - (row * rowSpacing);

            items[i].anchoredPosition = new Vector2(x, y);
        }

        float column1Height = column1Count > 0 ? 
            (column1Count - 1) * rowSpacing + items[0].rect.height : 0f;

        float column2Height = column2Count > 0 ? 
            (column2Count - 1) * rowSpacing + items[1].rect.height + secondColumnYOffset : 0f;

        float contentHeight = Mathf.Max(column1Height, column2Height) + topPadding + bottomPadding;

        content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentHeight);
    }
}
