using NaughtyAttributes;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

[RequireComponent(typeof(PlayerInput))]
public class InputHandler : MonoBehaviour
{
    private PlayerInput pinp;
    private InputAction navigate;
    private InputAction submit;

    private InputAction openMenu;

    private InputAction mouseDelta;

    public static Action<Vector2> Navigating;

    public static Action Submit;

    public static Action OpenMenu;

    [Header("NavSettings")]
    [HorizontalLine(4, EColor.Red)]
    [SerializeField]
    private float deadzone = 0.5f;

    [SerializeField]
    [Range(-1, 1)]
    private float ChangeNavThreshold = 0.5f;

    [SerializeField]
    private float initialRepeatDelay = 0.3f;

    [SerializeField]
    private float repeatRate = 0.12f;

    [SerializeField]
    private float mouseMoveThreshold = 0.5f;

    private Vector2 lockedDir;

    private float nextRepeatTime;

    private bool navLocked;

    private Coroutine navCoroutine;

    public static CurrentControlMode CurrentMode { get; private set; }
    public static Action<CurrentControlMode> ControlModeSwitched;

    private void Awake()
    {
        pinp = GetComponent<PlayerInput>();
        pinp.ActivateInput();

        submit = pinp.currentActionMap.FindAction("Select");
        navigate = pinp.currentActionMap.FindAction("NavigateUI");
        openMenu = pinp.currentActionMap.FindAction("OpenMenu");
        mouseDelta = pinp.currentActionMap.FindAction("MousePos");

        mouseDelta.performed += MouseDelta_performed;
        openMenu.performed += OpenMenu_started;
        submit.performed += Submit_started;
        navigate.performed += Navigate_started;
        navigate.canceled += Navigate_canceled;
    }

    

    private void MouseDelta_performed(InputAction.CallbackContext obj)
    {
        if (obj.ReadValue<Vector2>().magnitude > mouseMoveThreshold)
        {
            SetCurrentControlMode(CurrentControlMode.Mouse);
        }
    }

    private void OpenMenu_started(InputAction.CallbackContext obj)
    {
        OpenMenu?.Invoke();
    }

    private void Navigate_started(InputAction.CallbackContext obj)
    {
        Vector2 input = obj.ReadValue<Vector2>();

        if (input.magnitude < deadzone)
        {
            return;
        }

        SetCurrentControlMode(CurrentControlMode.Controller);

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

    private void LockNav(Vector2 dir)
    {
        ResetNavigation();

        lockedDir = GetNavDir(dir);
        navLocked = true;

        BeginNav();

        navCoroutine = StartCoroutine(RepeatNav());
    }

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

    private void Navigate_canceled(InputAction.CallbackContext obj)
    {
        ResetNavigation();
    }

    private Vector2 GetNavDir(Vector2 dir)
    {
        if (dir.magnitude < deadzone)
        {
            return Vector2.zero;
        }

        return dir.normalized;
    }

    private void BeginNav()
    {
        Navigating?.Invoke(lockedDir);
    }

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

    private void Submit_started(InputAction.CallbackContext obj)
    {
        Submit?.Invoke();
    }

    private void OnDestroy()
    {
        submit.performed -= Submit_started;
        navigate.performed -= Navigate_started;
        openMenu.performed -= OpenMenu_started;

        ResetNavigation();
    }

    public static void SetCurrentControlMode(CurrentControlMode mode)
    {
        if (CurrentMode == mode)
        {
            return;
        }

        CurrentMode = mode;
        ControlModeSwitched?.Invoke(mode);
    }
}

public enum CurrentControlMode
{
    Mouse,
    Controller
}