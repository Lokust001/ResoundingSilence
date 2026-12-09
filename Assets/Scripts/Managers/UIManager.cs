/*
* Author: Tyler
* Contributors:
* Last Modified: 12/2/2026
* Summary: Manages which UI menus are open at any given time. 
*          If there's anything that pertains to the UI as a whole, it's here.
* To Do:   N/A
*/

using NaughtyAttributes;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class UIManager : BaseManager
{
    #region Variables

    #region InspectorFacing

    [SerializeField]
    private Canvas mainCanvasPrefab;

    [SerializeField]
    private List<MenuBase> menuPrefabs = new();

    [SerializeField]
    private bool EnableDebugConsole;

    [SerializeField]
    [ShowIf(nameof(EnableDebugConsole))]
    private DebugConsole DebugConsolePrefab;

    #endregion

    #region Private
    public Canvas MainCanvas { get; private set; }
    private readonly List<MenuBase> unInstantiatedMenus = new();

    public static UIManager Instance;


    private Stack<UiMenuType> menuStack = new();

    public UiMenuType CurrentMenuType => menuStack.Count > 0 ? menuStack.Peek() : UiMenuType.None;

    private readonly Dictionary<UiMenuType, List<MenuBase>> instantiatedMenus = new();

    private List<MenuBase> currentlyOpenedMenus = new();

    private GameObject debugConsole;

    #endregion

    #endregion

    #region Setup

    /// <summary>
    /// Initializes the UI systems.
    /// </summary>
    /// <returns></returns>
    public override async Awaitable InitManager()
    {
        await base.InitManager();

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }


        await SetUpCanvas();
        await InitMenus();
        await SetupPublicEvents();


        await Task.CompletedTask;
    }

    /// <summary>
    /// Creates the canvas
    /// </summary>
    /// <returns></returns>
    private async Awaitable SetUpCanvas()
    {
        MainCanvas = Instantiate(mainCanvasPrefab, transform);

        await Task.CompletedTask;
    }

    /// <summary>
    /// Sets up all of the lists with the menus in them to spread 
    /// the instantiation load throughout the game
    /// </summary>
    /// <returns></returns>
    private async Awaitable InitMenus()
    {
        //ensures there aren't any menus open at base (this statement should always return false)
        if (instantiatedMenus.Keys.Count > 0)
        {
            foreach (UiMenuType key in instantiatedMenus.Keys)
            {
                List<MenuBase> menus = instantiatedMenus[key];

                foreach (MenuBase menu in menus)
                {
                    Destroy(menu.gameObject);
                }
            }
            instantiatedMenus.Clear();
        }


        foreach (MenuBase menuPrefab in menuPrefabs)
        {
            unInstantiatedMenus.Add(menuPrefab);
        }

        menuStack = new();

        await Task.CompletedTask;
    }

    /// <summary>
    /// All public event subscriptions go here
    /// </summary>
    /// <returns></returns>
    private async Awaitable SetupPublicEvents()
    {
        if (!AppManager.Instance.EnableTestingMode)
        {
            GenericPublicEvents.AllManagersInitialized += GoToMainMenu;
        }


        UIPublicEvents.UpdateUIManagerStack += UpdateUiManagerStack;
        InputPublicEvents.ToggleUpgradeMenuPressed += ToggleUpgradeMenu;
        InputPublicEvents.ToggleDebugConsole += ToggleDebugConsole;
        UIPublicEvents.CurrentMenuClosed += CloseCurrentMenus;
        InputPublicEvents.PausePressed += TogglePauseMenu;
        GenericPublicEvents.ReturnToMainMenu += GoToMainMenu;

        await Task.CompletedTask;
    }

    /// <summary>
    /// all public event unsubscriptions go here.
    /// </summary>
    private void OnDestroy()
    {
        GenericPublicEvents.AllManagersInitialized -= GoToMainMenu;
        UIPublicEvents.UpdateUIManagerStack -= UpdateUiManagerStack;
        InputPublicEvents.ToggleUpgradeMenuPressed -= ToggleUpgradeMenu;
        InputPublicEvents.ToggleDebugConsole -= ToggleDebugConsole;
        UIPublicEvents.CurrentMenuClosed -= CloseCurrentMenus;
        InputPublicEvents.PausePressed -= TogglePauseMenu;
        GenericPublicEvents.ReturnToMainMenu -= GoToMainMenu;
    }

    /// <summary>
    /// deconstructs
    /// </summary>
    /// <returns></returns>
    public override async Awaitable DeconstructManager()
    {
        await base.DeconstructManager();

        menuStack.Clear();
        await InitMenus();
        UpdateUiManagerStack(UiMenuType.MainMenu);
    }

    #endregion

    #region Wrappers

    /// <summary>
    /// opens the main menu once all managers are initialized
    /// </summary>
    private void GoToMainMenu()
    {
        if (menuStack.Count > 0)
        {
            menuStack.Clear();
        }

        UpdateUiManagerStack(UiMenuType.MainMenu);
    }

    /// <summary>
    /// Enables and disables the pause menu
    /// </summary>
    private void TogglePauseMenu()
    {
        //can only open pause menu from in game
        if (menuStack.Peek() == UiMenuType.PlayerHUD)
        {
            UpdateUiManagerStack(UiMenuType.Pause);
        }
        else if (menuStack.Peek() == UiMenuType.Pause)
        {
            CloseCurrentMenus();
        }
    }

    /// <summary>
    /// turns on and off the debug console
    /// </summary>
    private void ToggleDebugConsole()
    {
        if (!EnableDebugConsole)
        {
            return;
        }

        if (debugConsole == null)
        {
            debugConsole = Instantiate(DebugConsolePrefab, MainCanvas.transform).gameObject;
        }
        else
        {
            debugConsole.SetActive(!debugConsole.activeInHierarchy);
        }

        if (debugConsole.activeInHierarchy)
        {
            debugConsole.GetComponent<DebugConsole>().OpenDebugConsole();
        }
    }

    /// <summary>
    /// Toggles the visibility of the upgrade menu
    /// 
    /// TODO: add in more constraints
    /// </summary>
    private void ToggleUpgradeMenu()
    {
        //Close upgrade menu
        if (menuStack.Peek() == UiMenuType.UpgradeMenu)
        {
            CloseCurrentMenus();
            return;
        }

        //can open upgrade menu from hud
        if (menuStack.Peek() == UiMenuType.PlayerHUD)
        {
            UIPublicEvents.UpdateUIManagerStack(UiMenuType.UpgradeMenu);
            return;
        }
    }

    #endregion

    #region SwappingMenus

    /// <summary>
    /// Updates the currentyOpenedMenus stack
    /// </summary>
    /// <param name="menuType"> the new menu to open </param>
    /// <exception cref="System.Exception"></exception>
    private void UpdateUiManagerStack(UiMenuType menuType = UiMenuType.None)
    {
        //edge case exceptions
        if (menuType == UiMenuType.None)
        {
            throw new System.Exception($"Tried to open a menu with type {menuType}");
        }

        //updates the stack with the newest menu type
        menuStack.Push(menuType);

        //opens all of the new menus
        OpenMenus();
    }

    /// <summary>
    /// opens all menus that have the menu type of the top of currentlyOpenedMenus
    /// </summary>
    private void OpenMenus()
    {
        TurnOffMenus();

        TurnOnCurrentMenus();

        if (CurrentMenuType != UiMenuType.MainMenu && (CurrentlyInFullscreenMenu() || IsCurrentMenuFullscreenPopup()))
        {
            Time.timeScale = 0.0f;
        }
        else
        {
            Time.timeScale = 1.0f;
        }

        foreach (MenuBase menu in currentlyOpenedMenus)
        {
            menu.gameObject.SetActive(true);
            menu.TurnOnMenu(true);
        }

        UIPublicEvents.FullscreenUIMenuOpened?.Invoke(CurrentMenuType != UiMenuType.PlayerHUD);
    }

    /// <summary>
    /// turns off all the menus in currentlyopenedmenus
    /// </summary>
    private void TurnOffMenus()
    {
        if (currentlyOpenedMenus.Count > 0 && !IsCurrentMenuFullscreenPopup())
        {
            foreach (MenuBase menu in currentlyOpenedMenus)
            {
                if (menu.IsActive)
                {
                    menu.TurnOnMenu(false);
                    menu.gameObject.SetActive(false);
                }
            }
        }

        currentlyOpenedMenus = instantiatedMenus.ContainsKey(CurrentMenuType) ? currentlyOpenedMenus = instantiatedMenus[CurrentMenuType].ToList() : new();
    }

    /// <summary>
    /// enables the menus that are of the current menu
    /// </summary>
    private void TurnOnCurrentMenus()
    {
        //just a temporary list to move the needed menuprefabs from uninstantiatedMenus to instantiatedMenus
        List<MenuBase> tempSwapList = new();

        //grabs all menus with the right type from the menu prefabs
        foreach (MenuBase unInstantiatedMenu in unInstantiatedMenus)
        {
            if (unInstantiatedMenu.GetThisMenuType == menuStack.Peek())
            {
                tempSwapList.Add(unInstantiatedMenu);

            }
        }

        //removes the prefab from the list and spawns in the menu
        foreach (MenuBase menuPrefab in tempSwapList)
        {
            unInstantiatedMenus.Remove(menuPrefab);
            MenuBase instantiatedMenu = Instantiate(menuPrefab, MainCanvas.transform);

            if (!instantiatedMenus.ContainsKey(CurrentMenuType))
            {
                instantiatedMenus.Add(CurrentMenuType, new());
            }
            instantiatedMenus[CurrentMenuType].Add(instantiatedMenu);
            currentlyOpenedMenus.Add(instantiatedMenu);
            //instantiatedMenu.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Closes all menus that are open right now and opens the next menu
    /// </summary>
    public void CloseCurrentMenus()
    {
        if (menuStack.Count <= 1)
        {
            throw new System.Exception("Tried to close the menu thats the last menu in the stack");
        }

        menuStack.Pop();
        OpenMenus();
    }



    #endregion

    #region GettersSetters

    /// <summary>
    /// Gets the reference to the mainCanvas
    /// </summary>
    /// <returns></returns>
    public Canvas GetMainCanvas()
    {
        return MainCanvas;
    }

    /// <summary>
    /// Gets the menuType that is currently open
    /// </summary>
    /// <returns></returns>
    public UiMenuType GetCurrentMenu()
    {
        if (menuStack == null || menuStack.Count <= 0)
        {
            return UiMenuType.None;
        }

        return menuStack.Peek();
    }

    /// <summary>
    /// Returns whether or not the player is currently in a fullscreen menu or in the game world proper.
    /// </summary>
    /// <returns></returns>
    public bool CurrentlyInFullscreenMenu()
    {
        if (menuStack.Count <= 0)
        {
            if (AppManager.Instance.EnableTestingMode)
            {
                return false;
            }

            throw new System.Exception("No menus opened");
        }

        return (menuStack.Peek() == UiMenuType.MainMenu ||
                menuStack.Peek() == UiMenuType.UpgradeMenu ||
                menuStack.Peek() == UiMenuType.Settings ||
                menuStack.Peek() == UiMenuType.Pause ||
                menuStack.Peek() == UiMenuType.Tarot);
    }

    /// <summary>
    /// Returns if the current menu is a popup that requires another menu below it
    /// </summary>
    /// <returns></returns>
    /// <exception cref="System.Exception"></exception>
    public bool IsCurrentMenuFullscreenPopup()
    {
        if (menuStack.Count <= 0)
        {
            if (AppManager.Instance.EnableTestingMode)
            {
                return false;
            }

            throw new System.Exception("No menus opened");
        }

        return (menuStack.Peek() == UiMenuType.WeaponSwapping ||
                menuStack.Peek() == UiMenuType.HuntBoard);
    }

    /// <summary>
    /// returns if the player's movements should be blocked or not
    /// </summary>
    /// <returns></returns>
    /// <exception cref="System.Exception"></exception>
    public bool IsPlayerInMenuThatBlocksMovement()
    {
        if (menuStack.Count <= 0)
        {
            if (AppManager.Instance.EnableTestingMode)
            {
                return false;
            }

            throw new System.Exception("No menus opened");
        }

        return (menuStack.Peek() == UiMenuType.PlayerHUD);
    }

    #endregion
}

public enum UiMenuType
{
    None,
    MainMenu,
    UpgradeMenu,
    PlayerHUD,
    Settings,
    Pause,
    Tarot,
    WeaponSwapping,
    HuntBoard,
    FirstWeaponMenu,
    Testing,
    WinLoseScreen
}
