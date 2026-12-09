/*
* Author: Tyler
* Contributors:
* Last Modified: 09/22/2026
* Summary: Contains all of the button functions for the main menu.
* To Do:   N/A
*/

using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class MainMenuController : MenuBase
{
    [SerializeField]
    private bool SkipTarotMenu = false;
    [SerializeField]
    private GameObject testingMenuContainer;

    [SerializeField]
    private GameObject CreditsContainer;

    [SerializeField]
    private GameObject mainContainer;

    public List<MainMenuSetData> sets = new();

    private List<MainMenuSetData> uninitSets = new();

    private List<MainMenuSetData> initSets = new();

    /// <summary>
    /// inits the sets on awake
    /// </summary>
    private void Awake()
    {
        CreditsContainer.SetActive(false);
        mainContainer.SetActive(true);


        for (int i = 0; i < sets.Count; i++)
        {
            sets[i].ID = i;
        }

        uninitSets.AddRange(sets.ToList());
    }

    /// <summary>
    /// destroys all the menu sets
    /// </summary>
    protected override void OnDestroy()
    {
        if (initSets.Count > 0)
        {
            foreach (MainMenuSetData data in initSets)
            {
                Destroy(data.Set);
            }
        }
        
    }


    /// <summary>
    /// opens a set when the menu turns on
    /// </summary>
    protected override void MenuOpenedSucessfully()
    {
        base.MenuOpenedSucessfully();
        PickRandomMainMenuSet();
    }

    /// <summary>
    /// Turns off the sets when the menu closes
    /// </summary>
    protected override void MenuClosedSucessfully()
    {
        base.MenuClosedSucessfully();
        List<MainMenuSetData> openSets = initSets.Where(x => x.Set.activeInHierarchy).ToList();
        if (openSets.Count > 0)
        {
            foreach (MainMenuSetData set in openSets)
            {
                set.Set.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Opens a random menu set
    /// </summary>
    /// <exception cref="System.Exception"></exception>
    private void PickRandomMainMenuSet()
    {
        int idToPick = Random.Range(0, sets.Count);

        MainMenuSetData set = initSets.FirstOrDefault(x => x.ID == idToPick);

        if (set == default)
        {
            MainMenuSetData dataToSpawn = uninitSets.FirstOrDefault(x => x.ID == idToPick);

            if (dataToSpawn == default)
            {
                throw new System.Exception("Could not find a main menu set with a valid id");
            }

            GameObject temp = Instantiate(dataToSpawn.Set, UIManager.Instance.transform, true);

            set = new(temp, dataToSpawn);

            uninitSets.Remove(dataToSpawn);
            initSets.Add(set);
        }

        MainCameraManager.Instance.stopFollow();
        MainCameraManager.Instance.MoveCam(set.CamPosition, Quaternion.Euler(set.CamRotation));
        set.Set.SetActive(true);

        List<MainMenuSetData> unusedSets = initSets.Where(x => x.ID != idToPick).ToList();

        foreach (MainMenuSetData setToTurnOff in unusedSets)
        {
            if (setToTurnOff.Set.activeInHierarchy)
            {
                setToTurnOff.Set.SetActive(false);
            }
        }
    }

    #region main menu buttons

    /// <summary>
    /// starts the game
    /// </summary>
    public void StartGame()
    {
        if (SkipTarotMenu)
        {
            GenericPublicEvents.StartGamePressed?.Invoke();
            UIPublicEvents.UpdateUIManagerStack?.Invoke(UiMenuType.PlayerHUD);
        }
        else
        {
            UIPublicEvents.UpdateUIManagerStack?.Invoke(UiMenuType.Tarot);
            GenericPublicEvents.LeavingMainMenu?.Invoke();
        }

    }


    /// <summary>
    /// quits the game
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Quitting Game");
        Application.Quit();
    }

    /// <summary>
    /// opens/closes the settings menu
    /// 
    /// DOES NOT WORK RN
    /// </summary>
    public void ToggleSettings()
    {
        Debug.Log("Toggling Settings");
        UIPublicEvents.UpdateUIManagerStack?.Invoke(UiMenuType.Settings);
    }

    /// <summary>
    /// opens/closes the credits menu
    /// </summary>
    public void ToggleCredits()
    {
        bool turnOn = CreditsContainer.activeInHierarchy;

        CreditsContainer.SetActive(!turnOn);
        mainContainer.SetActive(turnOn);
        PickRandomMainMenuSet();
    }

    /// <summary>
    /// enables and disables the testing menu
    /// </summary>
    public void ToggleTestMenu()
    {
        testingMenuContainer.SetActive(!testingMenuContainer.activeInHierarchy);
    }

    #endregion

    #region testing menu buttons

    /// <summary>
    /// swaps over to the upgrade menu
    /// </summary>
    public void EnableUpgradeMenu()
    {
        UIPublicEvents.UpdateUIManagerStack?.Invoke(UiMenuType.UpgradeMenu);
    }

    /// <summary>
    /// swaps over to the player hud
    /// </summary>
    public void EnablePlayerHUD()
    {
        UIPublicEvents.UpdateUIManagerStack?.Invoke(UiMenuType.PlayerHUD);
    }
    #endregion
}

[System.Serializable]
public class MainMenuSetData
{
    public GameObject Set;
    public Vector3 CamPosition;
    public Vector3 CamRotation;

    [HideInInspector]
    public int ID;

    public MainMenuSetData(GameObject set, MainMenuSetData copy)
    {
        Set = set;
        CamPosition = copy.CamPosition;
        CamRotation = copy.CamRotation;
        ID = copy.ID;
    }
}
