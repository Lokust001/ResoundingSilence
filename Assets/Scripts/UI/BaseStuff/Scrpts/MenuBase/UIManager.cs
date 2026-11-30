using System.Collections.Generic;
using UnityEngine;

public class UIManagerTEST : MonoBehaviour
{

    private readonly Stack<MenuController> menus = new();

    //this is so sick that I can do this
    public MenuController CurrentMenu => menus.Count > 0 ? menus.Peek() : null;

    [SerializeField]
    [Header("Just here for testing")]
    private MenuController upgradeMenu;

    private void Awake()
    {

        SetUpActions();
    }

    private void SetUpActions()
    {
        InputHandler.OpenMenu += OpenUpgradeMenu;
    }

    private void OnDestroy()
    {
        InputHandler.OpenMenu -= OpenUpgradeMenu;
    }

    private void OpenUpgradeMenu()
    {
        if (CurrentMenu != null && CurrentMenu == upgradeMenu)
        {
            CloseCurrentMenu();
        }
        else
        {
            OpenMenu(upgradeMenu);
        }
        
    }    
    public void OpenMenu(MenuController menu)
    {
        if (menu == null || menu == CurrentMenu)
        {
            return;
        }

        CurrentMenu?.TurnOnMenu(false);

        menus.Push(menu);

        menu.gameObject.SetActive(true);
        menu.TurnOnMenu(true);
    }

    public void CloseCurrentMenu()
    {
        if (CurrentMenu == null)
        {
            return;
        }

        MenuController closingMenu = menus.Pop();

        closingMenu.TurnOnMenu(false);
        closingMenu.gameObject.SetActive(false);

        CurrentMenu?.TurnOnMenu(true);
    }

    public void CloseAllMenus()
    {
        while (menus.Count > 0)
        {
            MenuController menu = menus.Pop();

            menu.TurnOnMenu(false);
            menu.gameObject.SetActive(false);
        }
    }
}
