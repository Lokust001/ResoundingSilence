/******************************************************************************
 * Author: Brad Dixon
 * Contributors:
 * Last Modified: 12/8/2026
 * Brief: Contains basic animation events that can be called for objects that don't normally have a script.
 * TODO: Add functions as needed
 * ***************************************************************************/
using UnityEngine;

public class BasicAnimationEventBehaviour : MonoBehaviour
{
    /// <summary>
    /// Subsribes to the restart game event
    /// </summary>
    private void OnEnable()
    {
        GenericPublicEvents.RestartGame += ClearForGameRestart;
    }

    /// <summary>
    /// Unsubscribes to the restart game event
    /// </summary>
    private void OnDisable()
    {
        GenericPublicEvents.RestartGame -= ClearForGameRestart;
    }

    /// <summary>
    /// Destroys object on game restart.
    /// </summary>
    private void ClearForGameRestart()
    {
        Destroy(this.gameObject);
    }

    /// <summary>
    /// Destroys the animated gamed object when this is called
    /// </summary>
    public void DestroyGameObject()
    {
        Destroy(this.gameObject);
    }
}
