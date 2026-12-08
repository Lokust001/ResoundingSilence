/*
* Author: Tyler
* Contributors: Brad Dixon
* Last Modified: 12/2/2026
* Summary: Reads in all the player's inputs and throws them through public events
* To Do:   Add more player inputs as needed.
*/


using NaughtyAttributes;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

//needs the playerinput to function
[RequireComponent(typeof(PlayerInput))]
public class InputManager : BaseManager
{
    public const string MidRunInputString = "MidRun";

    public const string UINavigationString = "InUI";

    public static InputManager Instance;

    public Vector2 CurrentMousePosition;

    public bool ControllerIsEnabled;

    private PlayerInput pInput;
    private InputAction ToggleDebugConsole;

    #region Mid Run InputActions
    private InputAction move;
    private InputAction shoot;
    private InputAction aim;
    private InputAction abilityOne;
    private InputAction abilityTwo;
    private InputAction interact;
    private InputAction dash;
    private InputAction toggleUpgradeMenuInMidRun;
    private InputAction pause;
    private InputAction swapWeapon;

    #endregion

    #region UINavigation

    private InputAction navigate;

    private InputAction submit;

    private InputAction cancel;

    private InputAction UIInteract;

    private InputAction UIToggleUpgrade;

    private InputAction UIDebugConsole;

    private InputAction TogglePauseUI;

    private InputAction SwitchTabLeft;

    private InputAction SwitchTabRight;

    [SerializeField]
#pragma warning disable CS0414
    private bool ShowControllerOptions = false;
#pragma warning restore CS0414

    [HorizontalLine(4, EColor.Red)]
    [SerializeField]
    [ShowIf(nameof(ShowControllerOptions))]
    private float deadzone = 0.5f;

    [SerializeField]
    [Range(-1, 1)]
    [ShowIf(nameof(ShowControllerOptions))]
    private float ChangeNavThreshold = 0.5f;

    [SerializeField]
    [ShowIf(nameof(ShowControllerOptions))]
    private float initialRepeatDelay = 0.3f;

    [SerializeField]
    [ShowIf(nameof(ShowControllerOptions))]
    private float repeatRate = 0.12f;

    private Vector2 lockedDir;

    private bool navLocked;

    private Coroutine navCoroutine;

    #endregion

    #region Setup
    /// <summary>
    /// initializes the player inputs
    /// </summary>
    /// <returns></returns>
    public async override Awaitable InitManager()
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

        await SetUpInputActions();
    }

    /// <summary>
    /// Performs first time set up for the input actions
    /// </summary>
    /// <returns></returns>
    private async Awaitable SetUpInputActions()
    {
        //grabs the player input and enables the map
        pInput = GetComponent<PlayerInput>();
        pInput.currentActionMap = pInput.actions.FindActionMap(UINavigationString, true);
        pInput.currentActionMap.Enable();



        EnableEvergreenPublicEvents();
        //sets up the individual input actions
        EnableUIPublicEvents();

        await Task.CompletedTask;
    }



    /// <summary>
    /// enables the evergreen public events
    /// </summary>
    private void EnableEvergreenPublicEvents()
    {
        pInput.onControlsChanged += PInput_onControlsChanged;

        UIPublicEvents.FullscreenUIMenuOpened += ToggleActionMap;
        GenericPublicEvents.AllManagersInitialized += ThrowCurrentControlScheme;
    }

    /// <summary>
    /// disables the evergreen public events
    /// </summary>
    private void DisableEvergreenPublicEvents()
    {
        pInput.onControlsChanged -= PInput_onControlsChanged;

        UIPublicEvents.FullscreenUIMenuOpened -= ToggleActionMap;
        GenericPublicEvents.AllManagersInitialized -= ThrowCurrentControlScheme;

    }


    /// <summary>
    /// unsubscribes from all public events
    /// </summary>
    private void OnDestroy()
    {
        DisableEvergreenPublicEvents();
        DisablePlayerInputs();
    }

    /// <summary>
    /// deconstructs when restarting
    /// </summary>
    /// <returns></returns>
    public override async Awaitable DeconstructManager()
    {
        await base.DeconstructManager();

        ToggleActionMap(true);
    }

    #endregion

    #region Control Scheme Changing
    /// <summary>
    /// Triggers when the player swaps their input controls
    /// </summary>
    /// <param name="obj"></param>
    private void PInput_onControlsChanged(PlayerInput obj)
    {
        ThrowCurrentControlScheme();
    }

    /// <summary>
    /// Calls sub functions depending on the type of control scheme thats currently being used
    /// </summary>
    private void ThrowCurrentControlScheme()
    {
        if (pInput.currentControlScheme.ToLower() == "controller")
        {
            ControllerEnabled();
        }
        else if (pInput.currentControlScheme.ToLower() == "keyboardmouse")
        {
            KeyboardMouseEnabled();
        }
    }

    /// <summary>
    /// throws an event when the controller becomes enabled
    /// </summary>
    private void ControllerEnabled()
    {
        ControllerIsEnabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        InputPublicEvents.ControllerEnabled?.Invoke();
    }

    /// <summary>
    /// throws an event when the keyboard and mouse become enabled
    /// </summary>
    private void KeyboardMouseEnabled()
    {
        ControllerIsEnabled = false;
        Cursor.lockState = CursorLockMode.None;
        InputPublicEvents.KeyboardMouseEnabled?.Invoke();
    }

    #endregion

    #region enabling and disabling public events

    /// <summary>
    /// Disables the players inputs
    /// </summary>
    public void DisablePlayerInputs()
    {
        DisableUIPublicEvents();
        DisableMidRunPublicEvents();
    }

    /// <summary>
    /// Enables the player's inputs
    /// 
    /// TODO: update with more cases as needed
    /// </summary>
    public void EnablePlayerInputs()
    {
        ToggleActionMap(UIManager.Instance.CurrentMenuType != UiMenuType.PlayerHUD);
    }

    /// <summary>
    /// Swaps the used action map
    /// </summary>
    /// <param name="isUi"> true is turn on ui menu, false is turn on mid run </param>
    public void ToggleActionMap(bool isUi)
    {
        if ((pInput.currentActionMap.name == UINavigationString) == isUi)
        {
            return;
        }

        SwapActionMap(isUi ? UINavigationString : MidRunInputString);

        if (isUi)
        {
            DisableMidRunPublicEvents();
            EnableUIPublicEvents();
        }
        else
        {
            DisableUIPublicEvents();
            EnableMidRunPublicEvents();
        }
    }

    /// <summary>
    /// swaps what action map is active
    /// </summary>
    /// <param name="mapToSwapTo"></param>
    private void SwapActionMap(string mapToSwapTo)
    {
        pInput.currentActionMap.Disable();
        pInput.SwitchCurrentActionMap(mapToSwapTo);
        pInput.currentActionMap.Enable();

    }


    /// <summary>
    /// disables the settings menu events
    /// </summary>
    private void DisableUIPublicEvents()
    {
        if (navigate == null)
        {
            return;
        }

        UIInteract.performed -= UIInteract_performed;
        cancel.performed -= Cancel_started;
        navigate.performed -= Navigate_started;
        navigate.canceled -= Navigate_canceled;
        submit.performed -= Submit_started;

        UIToggleUpgrade.performed -= ToggleUpgradeMenu_started;
        UIDebugConsole.performed -= ToggleDebugConsole_started;
    }

    /// <summary>
    /// enables the midrun public events
    /// </summary>
    private void EnableMidRunPublicEvents()
    {
        //needs to be redone every time the action map changes
        move = pInput.currentActionMap.FindAction("Move");
        shoot = pInput.currentActionMap.FindAction("Shoot");
        interact = pInput.currentActionMap.FindAction("Interact");
        aim = pInput.currentActionMap.FindAction("Aim");
        abilityOne = pInput.currentActionMap.FindAction("AbilityOne");
        abilityTwo = pInput.currentActionMap.FindAction("AbilityTwo");
        dash = pInput.currentActionMap.FindAction("Dash");
        toggleUpgradeMenuInMidRun = pInput.currentActionMap.FindAction("ToggleUpgradeMenu");
        pause = pInput.currentActionMap.FindAction("Pause");
        swapWeapon = pInput.currentActionMap.FindAction("SwapWeapon");
        ToggleDebugConsole = pInput.currentActionMap.FindAction("ToggleDebugConsole");



        move.performed += Move_performed;
        move.canceled += Move_canceled;
        shoot.started += Shoot_started;
        shoot.canceled += Shoot_canceled;
        interact.started += Interact_started;
        interact.canceled += Interact_canceled;
        aim.performed += Aim_performed;
        aim.canceled += Aim_canceled;
        abilityOne.started += AbilityOne_started;
        abilityOne.canceled += AbilityOne_canceled;

        abilityTwo.started += AbilityTwo_started;
        abilityTwo.canceled += AbilityTwo_canceled;

        dash.started += Dash_started;
        toggleUpgradeMenuInMidRun.started += ToggleUpgradeMenu_started;
        pause.started += Pause_started;
        swapWeapon.started += SwapWeapon_started;
        ToggleDebugConsole.started += ToggleDebugConsole_started;


    }

    /// <summary>
    /// enables the upgrade menu public events
    /// </summary>
    private void EnableUIPublicEvents()
    {
        navigate = pInput.currentActionMap.FindAction("Navigate");
        submit = pInput.currentActionMap.FindAction("Submit");
        cancel = pInput.currentActionMap.FindAction("Cancel");
        UIInteract = pInput.currentActionMap.FindAction("Interact");
        UIToggleUpgrade = pInput.currentActionMap.FindAction("ToggleUpgradeMenu");
        UIDebugConsole = pInput.currentActionMap.FindAction("OpenDebugConsole");
        TogglePauseUI = pInput.currentActionMap.FindAction("TogglePause");
        SwitchTabLeft = pInput.currentActionMap.FindAction("SwitchTabLeft");
        SwitchTabRight = pInput.currentActionMap.FindAction("SwitchTabRight");

        TogglePauseUI.performed += TogglePauseUI_performed;
        SwitchTabRight.performed += SwitchTabRight_performed;
        SwitchTabLeft.performed += SwitchTabLeft_performed;
        UIToggleUpgrade.performed += ToggleUpgradeMenu_started;
        UIDebugConsole.performed += ToggleDebugConsole_started;
        UIInteract.performed += UIInteract_performed;
        cancel.performed += Cancel_started;
        navigate.performed += Navigate_started;
        navigate.canceled += Navigate_canceled;
        submit.performed += Submit_started;
    }

    /// <summary>
    /// disables the mid run public events
    /// </summary>
    private void DisableMidRunPublicEvents()
    {
        if (move == null)
        {
            return;
        }

        move.performed -= Move_performed;
        move.canceled -= Move_canceled;
        shoot.started -= Shoot_started;
        shoot.canceled -= Shoot_canceled;
        interact.started -= Interact_started;
        interact.canceled -= Interact_canceled;
        aim.performed -= Aim_performed;
        aim.canceled -= Aim_canceled;
        abilityOne.started -= AbilityOne_started;
        abilityTwo.started -= AbilityTwo_started;
        dash.started -= Dash_started;
        toggleUpgradeMenuInMidRun.started -= ToggleUpgradeMenu_started;
        pause.started -= Pause_started;
        swapWeapon.started -= SwapWeapon_started;
        ToggleDebugConsole.started -= ToggleDebugConsole_started;
    }
    #endregion

    #region Mid Run InputHandling Functions

    /// <summary>
    /// Throws the movepressed public event
    /// </summary>
    /// <param name="obj"></param>
    private void Move_performed(InputAction.CallbackContext obj)
    {
        InputPublicEvents.MovePressed?.Invoke(obj.ReadValue<Vector2>());

    }

    /// <summary>
    /// Throws the movecancelled public event
    /// </summary>
    /// <param name="obj"></param>
    private void Move_canceled(InputAction.CallbackContext obj)
    {
        InputPublicEvents.MoveReleased?.Invoke();
    }

    /// <summary>
    /// Throws the shootpressed public event
    /// </summary>
    /// <param name="obj"></param>
    private void Shoot_started(InputAction.CallbackContext obj)
    {
        InputPublicEvents.ShootPressed?.Invoke();
    }

    /// <summary>
    /// Throws the shootcancelled public event
    /// </summary>
    /// <param name="obj"></param>
    private void Shoot_canceled(InputAction.CallbackContext obj)
    {
        InputPublicEvents.ShootReleased?.Invoke();
    }

    /// <summary>
    /// Throws the interactpressed public event
    /// </summary>
    /// <param name="obj"></param>
    private void Interact_started(InputAction.CallbackContext obj)
    {
        InputPublicEvents.InteractPressed?.Invoke();
    }

    /// <summary>
    /// Throws the interactcancelled public event
    /// </summary>
    /// <param name="obj"></param>
    private void Interact_canceled(InputAction.CallbackContext obj)
    {
        InputPublicEvents.InteractReleased?.Invoke();
    }

    /// <summary>
    /// Calls the public event that returns the mouse's position
    /// </summary>
    /// <param name="obj"></param>
    private void Aim_performed(InputAction.CallbackContext obj)
    {
        if (!ControllerIsEnabled)
        {
            CurrentMousePosition = obj.ReadValue<Vector2>();
            InputPublicEvents.MouseMoved?.Invoke(CurrentMousePosition);
        }
        else
        {
            InputPublicEvents.PlayerAimed?.Invoke(obj.ReadValue<Vector2>());
        }

    }

    /// <summary>
    /// triggers when the player stops moving the aim stick
    /// </summary>
    /// <param name="obj"></param>
    private void Aim_canceled(InputAction.CallbackContext obj)
    {
        InputPublicEvents.PlayerStoppedAiming?.Invoke();
    }

    /// <summary>
    /// Calls the public event for pressing the ability one button
    /// </summary>
    /// <param name="obj"></param>
    private void AbilityOne_started(InputAction.CallbackContext obj)
    {
        InputPublicEvents.AbilityOnePressed?.Invoke();
    }

    /// <summary>
    /// Calls the public event for pressing the ability two button
    /// </summary>
    /// <param name="obj"></param>
    private void AbilityTwo_started(InputAction.CallbackContext obj)
    {
        InputPublicEvents.AbilityTwoPressed?.Invoke();
    }

    /// <summary>
    /// Calls the public event for pressing the ability one button
    /// </summary>
    /// <param name="obj"></param>
    private void AbilityOne_canceled(InputAction.CallbackContext obj)
    {
        InputPublicEvents.AbilityOneReleased?.Invoke();
    }

    /// <summary>
    /// Calls the public event for pressing the ability two button
    /// </summary>
    /// <param name="obj"></param>
    private void AbilityTwo_canceled(InputAction.CallbackContext obj)
    {
        InputPublicEvents.AbilityTwoReleased?.Invoke();
    }

    /// <summary>
    /// Calls the public event for toggling the upgrade menu
    /// </summary>
    /// <param name="obj"></param>
    private void ToggleUpgradeMenu_started(InputAction.CallbackContext obj)
    {
        InputPublicEvents.ToggleUpgradeMenuPressed?.Invoke();
    }

    /// <summary>
    /// Calls the public event for dash
    /// </summary>
    /// <param name="obj"></param>
    private void Dash_started(InputAction.CallbackContext obj)
    {
        InputPublicEvents.DashPressed?.Invoke();
    }

    /// <summary>
    /// calls the public event that swaps the player's equipped weapon
    /// </summary>
    /// <param name="obj"></param>
    private void SwapWeapon_started(InputAction.CallbackContext obj)
    {
        InputPublicEvents.SwapWeaponPressed?.Invoke();
    }

    /// <summary>
    /// calls the public event that toggles the pause menu
    /// </summary>
    /// <param name="obj"></param>
    private void Pause_started(InputAction.CallbackContext obj)
    {
        InputPublicEvents.PausePressed?.Invoke();
    }
    #endregion

    #region UIInputFunctions

    /// <summary>
    /// Calls the menu to navigate
    /// </summary>
    /// <param name="obj"></param>
    private void Navigate_started(InputAction.CallbackContext obj)
    {
        Vector2 input = obj.ReadValue<Vector2>();

        if (input.magnitude < deadzone)
        {
            return;
        }

        if (!navLocked)
        {
            LockNav(input);
            return;
        }

        Vector2 newDir = GetNavDir(input);

        if (Vector2.Dot(lockedDir, newDir) < ChangeNavThreshold)
        {
            LockNav(input);
        }
    }

    /// <summary>
    /// locks the menu navigation in one direction
    /// </summary>
    /// <param name="dir"></param>
    private void LockNav(Vector2 dir)
    {
        ResetNavigation();

        lockedDir = GetNavDir(dir);
        navLocked = true;

        BeginNav();

        navCoroutine = StartCoroutine(RepeatNav());
    }

    /// <summary>
    /// repeats the navigation
    /// </summary>
    /// <returns></returns>
    private IEnumerator RepeatNav()
    {
        yield return new WaitForSecondsRealtime(initialRepeatDelay);
        do
        {
            BeginNav();
            yield return new WaitForSecondsRealtime(repeatRate);
        }
        while (navLocked);
    }

    /// <summary>
    /// cancels navigation
    /// </summary>
    /// <param name="obj"></param>
    private void Navigate_canceled(InputAction.CallbackContext obj)
    {
        ResetNavigation();
    }

    /// <summary>
    /// gets the direction that the direction is
    /// checks for deadzone
    /// </summary>
    /// <param name="dir"></param>
    /// <returns></returns>
    private Vector2 GetNavDir(Vector2 dir)
    {
        if (dir.magnitude < deadzone)
        {
            return Vector2.zero;
        }

        return dir.normalized;
    }

    /// <summary>
    /// sends the nav public event
    /// </summary>
    private void BeginNav()
    {
        InputPublicEvents.Navigating?.Invoke(lockedDir);
    }

    /// <summary>
    /// Disables the navigation coroutine
    /// </summary>
    private void ResetNavigation()
    {
        navLocked = false;
        lockedDir = Vector2.zero;

        if (navCoroutine != null)
        {
            StopCoroutine(navCoroutine);
            navCoroutine = null;
        }
    }

    /// <summary>
    /// throws the submit public event
    /// </summary>
    /// <param name="obj"></param>
    private void Submit_started(InputAction.CallbackContext obj)
    {

        InputPublicEvents.Submit?.Invoke();
    }

    /// <summary>
    /// throws the cancel event
    /// </summary>
    /// <param name="obj"></param>
    private void Cancel_started(InputAction.CallbackContext obj)
    {
        InputPublicEvents.Cancel?.Invoke();
    }

    /// <summary>
    /// throws the interact event
    /// </summary>
    /// <param name="obj"></param>
    private void UIInteract_performed(InputAction.CallbackContext obj)
    {
        InputPublicEvents.InteractPressed?.Invoke();
    }

    /// <summary>
    /// switch tab left
    /// </summary>
    /// <param name="obj"></param>
    private void SwitchTabLeft_performed(InputAction.CallbackContext obj)
    {
        InputPublicEvents.SwitchTab?.Invoke(true);
    }

    /// <summary>
    /// throws switching tab right
    /// </summary>
    /// <param name="obj"></param>
    private void SwitchTabRight_performed(InputAction.CallbackContext obj)
    {
        InputPublicEvents.SwitchTab?.Invoke(false);
    }

    /// <summary>
    /// Throws when pause is pressed in the ui
    /// </summary>
    /// <param name="obj"></param>
    private void TogglePauseUI_performed(InputAction.CallbackContext obj)
    {
        InputPublicEvents.PausePressed?.Invoke();
    }

    #endregion

    /// <summary>
    /// throws the event to turn on and off the debug console
    /// </summary>
    /// <param name="obj"></param>
    private void ToggleDebugConsole_started(InputAction.CallbackContext obj)
    {
        InputPublicEvents.ToggleDebugConsole?.Invoke();
    }
}
