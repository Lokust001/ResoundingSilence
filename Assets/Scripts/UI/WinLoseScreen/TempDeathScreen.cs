/*
* Author: Tyler
* Contributors: Brenden
* Last Modified: 12/2/2026
* Summary: temp death screen manager
* To Do:   N/A
*/

using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class TempDeathScreen : MenuBase
{

    [SerializeField]
    private TMP_Text titleText;

    /// <summary>
    /// controller support for when the menu opens
    /// </summary>
    private void OnEnable()
    {
        if (PlayerManager.Instance.CurrentPlayerHealth <= 0)
        {
            titleText.text = $"You Died";
        }
        else
        {
            titleText.text = $"You Win!";
        }
    }


    /// <summary>
    /// restarts da game
    /// </summary>
    public void RestartGame()
    {
        GenericPublicEvents.RestartGame?.Invoke();

    }
}
