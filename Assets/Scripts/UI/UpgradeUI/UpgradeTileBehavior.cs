/*
* Author: Tyler
* Contributors:
* Last Modified: 09/21/2026
* Summary: Controls an individual tile on the upgrade grid.
* To Do:   N/A
*/

using UnityEngine;
using UnityEngine.UI;


public class UpgradeTileBehavior : EquipItemSlot
{
    public bool isActive;
    public Vector2Int coords;


    public UpgradeTileData tileData;

    /// <summary>
    /// selection and tooltips
    /// </summary>
    public override void OnSelect()
    {
        base.OnSelect();

        if (equippedScriptable == null && tileData.glyph != null)
        {
            TooltipUIService.Instance.RequestTooltip(tileData.glyph);
        }
    }

    #region Tile Generation


    /// <summary>
    /// Sets the tile data that this tilebehavior has
    /// </summary>
    /// <param name="data"></param>
    public void SetTileData(UpgradeTileData data = null)
    {
        if (data == null)
        {
            isActive = false;

            coords = new Vector2Int(-1, -1);

            //temporary
            GetComponent<Image>().enabled = false;

            

            data = null;
            return;
        }

        
        tileData = data;

        isActive = data.isActive;

        ForceTurnOffSelection = !data.isActive;

        this.coords = data.coords;
        gameObject.name = $"Upgrade Tile: {coords.x}, {coords.y}";

        GetComponent<Image>().enabled = isActive;

        if (data.glyph != null)
        {
            GetComponent<Image>().color = data.glyph.glyphColor;
        }
    }

    public override bool TryPlace(ItemTransfer transfer)
    {
        if (!base.TryPlace(transfer))
        {
            return false;
        }

        tileData.SetPin(transfer.scriptable as PinScriptable);
        UIPublicEvents.PinChangedOnWeapon?.Invoke(tileData.pin);
        return true;
    }

    public override bool TryTake(out ItemTransfer transfer)
    {
        if (!base.TryTake(out transfer))
        {
            return false;
        }

        tileData.SetPin(null);
        UIPublicEvents.PinChangedOnWeapon?.Invoke(null);
        return true;
    }

    #endregion

}
