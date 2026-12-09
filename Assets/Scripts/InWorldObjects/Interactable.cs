/*
* Author: Dalsten Yan
* Contributors: Tyler
* Last Modified: 12/3/2026
* Summary: Allows an object to be interacted with via a UnityEvent
*/
using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    public UnityEvent interactionAction;
    private bool inRange = false;

    private PlayerController player;
    /// <summary>
    /// Adds the InteractPressed Action to this script's Interact method
    /// </summary>
    private void OnEnable()
    {
        InputPublicEvents.InteractPressed += Interact;
    }
    /// <summary>
    /// Removes the InteractPressed Action to this script's Interact method
    /// </summary>
    private void OnDisable()
    {
        InputPublicEvents.InteractPressed -= Interact;
    }
    /// <summary>
    /// Interacts with the interactable if they are in range
    /// </summary>
    private void Interact()
    {
        if (inRange && UIManager.Instance.GetCurrentMenu() == UiMenuType.PlayerHUD)
        {
            AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Interact);
            Debug.Log("Interact");
            interactionAction?.Invoke();
        }
    }

    /// <summary>
    /// Sets the inRange flag to true when player is in the trigger
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out var controller))
        {
            inRange = true;
            if (player == null)
            {
                player = controller;
            }
            player.InteractableNowInRange(gameObject);
        }
            

    }

    /// <summary>
    /// Sets the inRange flag to false when player leaves the trigger
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out var controller))
        {
            inRange = false;
            if (player == null)
            {
                player = controller;
            }
            player.InteractableOutOfRange(gameObject);
        }
    }

    /// <summary>
    /// leaves from the player interact
    /// </summary>
    private void OnDestroy()
    {
        player?.InteractableOutOfRange(gameObject);
    }
}
