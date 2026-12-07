/*
* Author: Tyler
* Contributors:
* Last Modified: 09/18/2026
* Summary: Manages the upgrade grid and menu. 
* To Do:   inventory, populate an already initialized grid.
*/

using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(EquippingBaseMenu))]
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
    private TMP_Text tooltipTextObject;

    [HideInInspector]
    public UpgradeTileGrid currentlyEnabledGrid;

    [ShowIf(nameof(settings), ShownSettings.References)]
    public List<UpgradeTarotCardBehavior> tarotSlots = new();

    private Dictionary<UpgradeTileGrid, List<UpgradeTileBehavior>> grids = new();

    [Space(4)]
    [SerializeField]
    [ShowIf(nameof(settings), ShownSettings.References)]
    private Transform EnabledTabTransform;

    [SerializeField]
    [ShowIf(nameof(settings), ShownSettings.References)]
    private Transform DisabledTabTransform;

    [SerializeField]
    private List<UpgradeMenuTab> TabTransforms = new();

    private int currentlyEnabledTab;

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

    private bool initialized = false;

    private EquippingBaseMenu equipMenu;
    #endregion



    #endregion

    #region Setup

    /// <summary>
    /// Populates everything once the menu is opened.
    /// </summary>
    protected override void MenuOpenedSucessfully()
    {
        if (equipMenu == null)
        {
            equipMenu = GetComponent<EquippingBaseMenu>();
        }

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

        SetUpGrids();

        PopulateInventory();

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
        InputPublicEvents.SwitchTab += SwitchTabOnButtonPress;
    }

    /// <summary>
    /// unsubscribes from all public events
    /// </summary>
    protected override void TearDownPublicEvents()
    {
        base.TearDownPublicEvents();
        UIPublicEvents.InventoryUpdated -= PopulateInventory;
        InputPublicEvents.SwitchTab -= SwitchTabOnButtonPress;
    }

    /// <summary>
    /// populates the inventory with pins
    /// </summary>
    private void PopulateInventory()
    {
        foreach (PinScriptable pin in MidRunDataManager.Instance.pinInventory)
        {
            InventoryItemSlot currentSlot = inventorySlots.Find(x => x.OwnedScriptable == pin);

            if (currentSlot == null)
            {
                InventoryItemSlot newSlot = Instantiate(inventoryPinSlot, transform as RectTransform);

                newSlot.SetOwnedItem(pin);
                inventorySlots.Add(newSlot);
                inventory.AddItem(newSlot.rectTrans);
                continue;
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

    #region Swapping Grids

    /// <summary>
    /// sets up the all the grids and removes unused ones
    /// </summary>
    private void SetUpGrids()
    {
        if (MidRunDataManager.Instance.equippedWeapons.All(x => x == null))
        {
            OpenGrid(testingGrids[0]);
            return;
        }

        currentlyEnabledTab = -1;

        DeleteNullAndDestroyedGrids();

        UpdateTabs();

        SwitchTab(TabTransforms[PlayerManager.Instance.weaponOnePulledOut ? 0 : 1]);
    }

    /// <summary>
    /// updates the icons for the top
    /// </summary>
    private void UpdateTabs()
    {
        List<BaseWeaponScriptable> equippedWeapons = MidRunDataManager.Instance.equippedWeapons;

        for (int i = 0; i < equippedWeapons.Count; i++)
        {
            if (equippedWeapons[i] == null)
            {
                TabTransforms[i].gameObject.SetActive(false);
                continue;
            }
            TabTransforms[i].gameObject.SetActive(true);
            TabTransforms[i].UpdateSprite(equippedWeapons[i].UIIcon);
        }
    }

    /// <summary>
    /// switches tabs according to button press
    /// </summary>
    /// <param name="isLeft"></param>
    private void SwitchTabOnButtonPress(bool isLeft)
    {
        int newindex = currentlyEnabledTab;

        newindex += isLeft ? -1 : 1;

        if (TabTransforms == null)
        {
            return;
        }

        TabTransforms.RemoveNullsFromList();

        if (TabTransforms.Count <= 0 || newindex < 0 || newindex >= TabTransforms.Count)
        {
            return;
        }

        SwitchTab(TabTransforms[newindex]);
    }

    /// <summary>
    /// switches tab according to tab
    /// </summary>
    /// <param name="tab"></param>
    public void SwitchTab(UpgradeMenuTab tab)
    {
        if (TabTransforms == null || tab == null || !tab.isActiveAndEnabled)
        {
            return;
        }

        TabTransforms.RemoveNullsFromList();

        if (TabTransforms.Count <= 0 || !TabTransforms.Contains(tab) || currentlyEnabledTab == TabTransforms.IndexOf(tab))
        {
            return;
        }

        currentlyEnabledTab = TabTransforms.IndexOf(tab);

        CloseCurrentGrid();

        foreach (UpgradeMenuTab trans in TabTransforms)
        {
            bool isEnabled = trans == tab;
            trans.transform.SetParent(isEnabled ? EnabledTabTransform : DisabledTabTransform);
            trans.SetTabStatus(isEnabled);

            if (isEnabled)
            {
                OpenGrid(MidRunDataManager.Instance.equippedWeapons[currentlyEnabledTab].upgradeGrid);
            }
           
        }
    }

    /// <summary>
    /// disables the current grid
    /// </summary>
    private void CloseCurrentGrid()
    {
        if (grids.Count <= 0 || !grids.ContainsKey(currentlyEnabledGrid))
        {
            return;
        }

        List<UpgradeTileBehavior> tilesToHide = grids[currentlyEnabledGrid];
   
        foreach (UpgradeTileBehavior tile in tilesToHide)
        {
            tile.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// deletes any null or destroyed grids, and unequips inventory
    /// </summary>
    private void DeleteNullAndDestroyedGrids()
    {
        List<UpgradeTileGrid> currentGrids =
            MidRunDataManager.Instance.equippedWeapons.Select(x => x.upgradeGrid != null ? x.upgradeGrid : null).ToList();

        currentGrids.RemoveNullsFromList();

        List<UpgradeTileGrid> gridsToRemove = new();

        foreach (KeyValuePair<UpgradeTileGrid, List<UpgradeTileBehavior>> grid in grids)
        {
            if (currentGrids.Contains(grid.Key))
            {
                continue;
            }

            foreach (UpgradeTileBehavior tile in grid.Value)
            {
                if (tile.EquippedOwner != null)
                {
                    tile.EquippedOwner.ReturnEquippedScriptableToSlot();
                }

                Destroy(tile.gameObject);
            }

            gridsToRemove.Add(grid.Key);
        }

        if (gridsToRemove.Count <= 0)
        {
            return;
        }

        foreach (UpgradeTileGrid grid in gridsToRemove)
        {
            grids.Remove(grid);
        }
    }
    #endregion
}
