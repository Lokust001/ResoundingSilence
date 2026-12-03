/*
* Author: Tyler
* Contributors:
* Last Modified: 09/18/2026
* Summary: Manages the upgrade grid and menu. 
* To Do:   inventory, populate an already initialized grid.
*/

using NaughtyAttributes;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeMenuController : MenuBase
{
    #region vars

    #region Setup
    private enum ShownSettings
    {
        None,
        References,
        Testing
    }

    [SerializeField]
    private ShownSettings settings;

    #endregion

    #region refs

    [SerializeField]
    [HorizontalLine(4, EColor.Green)]
    [ShowIf(nameof(settings), ShownSettings.References)]
    private Transform gridContainer;

    [SerializeField]
    [ShowIf(nameof(settings), ShownSettings.References)]
    private UpgradeTileBehavior tilePrefab;

    [SerializeField]
    [ShowIf(nameof(settings), ShownSettings.References)]
    private InventoryItemSlot inventoryPinSlot;


    [ShowIf(nameof(settings), ShownSettings.References)]
    public StaggeredColumnInventoryLayout inventory;


    [SerializeField]
    [ShowIf(nameof(settings), ShownSettings.References)]
    private Button swapGridsButton;

    [SerializeField]
    [ShowIf(nameof(settings), ShownSettings.References)]
    private TMP_Text tooltipTextObject;

    [HideInInspector]
    public UpgradeTileGrid currentlyEnabledGrid;

    [ShowIf(nameof(settings), ShownSettings.References)]
    public List<UpgradeTarotCardBehavior> tarotSlots = new();

    private Dictionary<UpgradeTileGrid, List<UpgradeTileBehavior>> grids = new();

    #endregion

    #region testing

    [SerializeField]
    [HorizontalLine(4, EColor.Red)]
    [ShowIf(nameof(settings), ShownSettings.Testing)]
    private bool enableTestMode;

    [SerializeField]
    [ShowIf(nameof(settings), ShownSettings.Testing)]
    private List<UpgradeTileGrid> testingGrids;

    [SerializeField]
    [ShowIf(nameof(settings), ShownSettings.Testing)]
    private bool DisableSwappingGrid;

    #endregion

    #region private
    public List<UpgradeTileBehavior> tilesInGrid { get; private set; } = new();

    public List<InventoryItemSlot> inventorySlots = new();

    private int gridHeight;
    private int gridWidth;
    #endregion

    

    #endregion

    #region Setup

    /// <summary>
    /// Populates everything once the menu is opened.
    /// </summary>
    protected override void MenuOpenedSucessfully()
    {
        List<TarotCardType> enabledTarots = MidRunDataManager.Instance.GetEnabledTarotCards();

        for (int i = 0; i < tarotSlots.Count; i++)
        {
            if (enabledTarots.Count <= i)
            {
                tarotSlots[i].SetTarotData(null);
            }
            else
            {
                tarotSlots[i].SetTarotData(StaticDataManager.Instance.tarotCards.FirstOrDefault(x => x.heldTarot == enabledTarots[i]));
            }
            
        }

        PopulateInventory();

        if (MidRunDataManager.Instance.equippedWeapons.All(x => x == null))
        {
            OpenGrid(testingGrids[0]);
        }
        else
        {
            OpenGrid(MidRunDataManager.Instance.equippedWeapons.First(x => x != null).upgradeGrid);
        }

        UIPublicEvents.UpgradeMenuOpened?.Invoke();
        UIPublicEvents.SetNewTooltipTextObject?.Invoke(tooltipTextObject);

        base.MenuOpenedSucessfully();
    }

    /// <summary>
    /// throws a public event when the upgrade menu closes
    /// </summary>
    protected override void MenuClosedSucessfully()
    {
        base.MenuClosedSucessfully();
        UIPublicEvents.UpgradeMenuClosed?.Invoke();

    }

    /// <summary>
    /// subscribes to all public events
    /// </summary>
    protected override void SetUpPublicEvents()
    {
        base.SetUpPublicEvents();

        UIPublicEvents.InventoryUpdated += PopulateInventory;
    }

    /// <summary>
    /// unsubscribes from all public events
    /// </summary>
    protected override void TearDownPublicEvents()
    {
        base.TearDownPublicEvents();
        UIPublicEvents.InventoryUpdated -= PopulateInventory;
    }

    /// <summary>
    /// populates the inventory with pins
    /// </summary>
    private void PopulateInventory()
    {
        foreach (PinScriptable pin in MidRunDataManager.Instance.pinInventory)
        {
            if (inventorySlots.Find(x => x.OwnedScriptable == pin) == null)
            {
                InventoryItemSlot newSlot = Instantiate(inventoryPinSlot, transform as RectTransform);
                 
                newSlot.SetOwnedItem(pin);
                inventorySlots.Add(newSlot);
                inventory.AddItem(newSlot.rectTrans);
            }
        }
    }



    /// <summary>
    /// Initializes the grid for the first time. TODO: replace testGrid with the grid of the actual weapon.
    /// </summary>
    /// <exception cref="System.Exception"></exception>
    private void OpenGrid(UpgradeTileGrid gridToInit = null)
    {
        gridHeight = gridToInit.height;
        gridWidth = gridToInit.width;

        GridLayoutGroup layoutG = gridContainer.GetComponent<GridLayoutGroup>();

        if (layoutG == null)
        {
            throw new System.Exception("Grid Container doesnt have a layout group");
        }

        //sets the number of columns
        layoutG.constraintCount = gridWidth;
        gridToInit.InitGrid();



        if (grids.Count > 0 && grids.TryGetValue(gridToInit, out List<UpgradeTileBehavior> initializedGrid))
        {
            foreach (UpgradeTileBehavior slot in initializedGrid)
            {
                slot.gameObject.SetActive(true);
            }
        }
        else
        {
            List<UpgradeTileBehavior> newSlotList = new();

            foreach (UpgradeTileData data in gridToInit.grid)
            {
                UpgradeTileBehavior newTile = Instantiate(tilePrefab, gridContainer);
                newSlotList.Add(newTile);
                newTile.SetTileData(data);
            }

            grids.Add(gridToInit, newSlotList);
        }

        currentlyEnabledGrid = gridToInit;
        UIPublicEvents.UpgradeGridInitialized?.Invoke();
    }

    #endregion


    #region ControllerSupport


  /*  #region movement


    /// <summary>
    /// moves the selected item to the right new item
    /// </summary>
    /// <param name="target"></param>
    /// <param name="direction"></param>
    public override void MoveSelectedItem(ControllerSupportedClickable target, int direction)
    {
        if (target == null)
        {
            //if we are in the inventory and move right
            if (currentFocus == FocusType.Inventory && direction == 2)
            {
                MoveFocusToGrid();
            }
            else if (currentFocus == FocusType.Grid)
            {
                if (direction == 6)
                {
                    MoveFocusToInventory();
                }
                if (direction == 4)
                {
                    MoveFocusToTarot();
                }
            }
            else if (currentFocus == FocusType.Tarot)
            {
                if (direction == 0 || direction == 1)
                {
                    MoveFocusToGrid();
                }
                if (direction == 7)
                {
                    MoveFocusToInventory();
                }
            }
        }
        //different behavior based on what we are
        else if (target is InventoryPinHolder invSlot)
        {
            ControllerUIService.Instance.DeselectCurrentObject();
            SelectInventoryItem(invSlot);

            if (inventoryContentRect == null)
            {
                inventoryContentRect = inventory.GetComponent<RectTransform>();
            }

            if (inventoryScrollRectTransform == null)
            {
                inventoryScrollRectTransform = inventoryScrollRect.GetComponent<RectTransform>();
            }

            inventoryContentRect.anchoredPosition = UtilityFunctions.GetNewScrollRectAnchoredPos(
                inventoryScrollRectTransform,
                ControllerUIService.Instance.currentlySelected.GetComponent<RectTransform>(),
                inventoryContentRect
                );
        }

        else if (target is UpgradeTileBehavior origTile)
        {
            if (origTile.isActive)
            {
                ControllerUIService.Instance.DeselectCurrentObject();
                SelectGridItem(origTile);
            }

            UpgradeTileBehavior NextGridTileInDirection = GetNextGridTile(origTile, direction);

            if (NextGridTileInDirection == null)
            {
                if (direction == 6)
                {
                    MoveFocusToInventory();
                }
                if (direction == 4)
                {
                    MoveFocusToTarot();
                }
            }
            else
            {
                ControllerUIService.Instance.DeselectCurrentObject();
                SelectGridItem(NextGridTileInDirection);
            }
        }

        else if (target is UpgradeMenuTarotCardUI tarot)
        {
            ControllerUIService.Instance.DeselectCurrentObject();
            SelectTarotCard(tarot);
        }
    }



    #endregion

    #region Selection

    /// <summary>
    /// selects the default inventory pin as the default
    /// </summary>
    public override void SelectDefault()
    {
        MoveFocusToInventory();
    }

    /// <summary>
    /// changes the selected object to be a specific tile
    /// </summary>
    /// <param name="slot"></param>
    private void SelectSpecificTile(ItemHolderSlot slot)
    {
        if (slot is UpgradeTileBehavior tile)
        {
            currentFocus = FocusType.Grid;
            SelectGridItem(tile);
        }
        if (slot is InventoryPinHolder inv)
        {
            currentFocus = FocusType.Inventory;
            SelectInventoryItem(inv);
        }

        ControllerUIService.Instance.MoveCarriedItem();
    }
    #endregion

    #region Grid

    /// <summary>
    /// Moves the player's cursor to the grid
    /// </summary>
    private void MoveFocusToGrid()
    {
        currentFocus = FocusType.Grid;
        SelectLastSelectedGridTile();
    }

    /// <summary>
    /// Selects the last selected grid tile.
    /// </summary>
    /// <exception cref="System.Exception"></exception>
    public void SelectLastSelectedGridTile()
    {
        //if youve selected an inventory slot, selects that one
        if (prevSelectedGridSlot != null)
        {
            SelectGridItem(prevSelectedGridSlot);
            return;
        }

        UpgradeTileBehavior defaultGridPin = tilesInGrid.FirstOrDefault(x => x.isActive == true);

        if (defaultGridPin == null)
        {
            throw new System.Exception("Grid has no active tiles");
        }

        SelectGridItem(defaultGridPin);
    }

    /// <summary>
    /// selects grid tile
    /// </summary>
    /// <param name="gridItem"></param>
    public void SelectGridItem(ControllerSupportedClickable gridItem)
    {
        prevSelectedGridSlot = gridItem;
        UIPublicEvents.SelectSpecificClickable?.Invoke(gridItem);
    }

    /// <summary>
    /// moves along an axis until it either returns an active grid tile or a null element (wall)
    /// </summary>
    /// <param name="startingTileInclusive"></param>
    /// <param name="direction"></param>
    /// <returns></returns>
    private UpgradeTileBehavior GetNextGridTile(UpgradeTileBehavior startingTileInclusive, int direction)
    {
        if (startingTileInclusive == null || startingTileInclusive.isActive)
        {
            return startingTileInclusive;
        }

        return GetNextGridTile(startingTileInclusive.adjacentTiles[direction], direction);
    }

    #endregion

    #region Inventory

    /// <summary>
    /// moves the player's cursor to the inventory
    /// </summary>
    public void MoveFocusToInventory()
    {
        currentFocus = FocusType.Inventory;

        SelectLastSelectedInventoryPin();
    }

    /// <summary>
    /// Selects the last selected inventory pin.
    /// </summary>
    /// <exception cref="System.Exception"></exception>
    public void SelectLastSelectedInventoryPin()
    {
        //if youve selected an inventory slot, selects that one
        if (prevSelectedInventorySlot != null)
        {
            SelectInventoryItem(prevSelectedInventorySlot);
            return;
        }

        InventoryPinHolder defaultInventoryPin = inventorySlots[0];

        if (defaultInventoryPin == null)
        {
            throw new System.Exception("Inventory is null");
        }

        SelectInventoryItem(defaultInventoryPin);
    }

    /// <summary>
    /// selects an inventory item
    /// </summary>
    /// <param name="inventoryItem"></param>
    public void SelectInventoryItem(ControllerSupportedClickable inventoryItem)
    {
        prevSelectedInventorySlot = inventoryItem;
        UIPublicEvents.SelectSpecificClickable?.Invoke(inventoryItem);
    }

    #endregion

    #region Tarot

    /// <summary>
    /// moves the cursor to the tarot card section
    /// </summary>
    private void MoveFocusToTarot()
    {
        currentFocus = FocusType.Tarot;
        SelectLastSelectedTarotTile();
    }

    /// <summary>
    /// Selects the last selected tarot card.
    /// </summary>
    /// <exception cref="System.Exception"></exception>
    public void SelectLastSelectedTarotTile()
    {
        //if youve selected an inventory slot, selects that one
        if (prevSelectedTarotCard != null)
        {
            SelectTarotCard(prevSelectedTarotCard);
            return;
        }

        UpgradeMenuTarotCardUI defaultTarotCard = tarotSlots[0];

        if (defaultTarotCard == null)
        {
            throw new System.Exception("Grid has no active tiles");
        }

        SelectTarotCard(defaultTarotCard);
    }

    /// <summary>
    /// selects a tarot card
    /// </summary>
    /// <param name="tarotCard"></param>
    public void SelectTarotCard(ControllerSupportedClickable tarotCard)
    {
        prevSelectedTarotCard = tarotCard;
        UIPublicEvents.SelectSpecificClickable?.Invoke(tarotCard);
    }

    #endregion*/

    #endregion
}
