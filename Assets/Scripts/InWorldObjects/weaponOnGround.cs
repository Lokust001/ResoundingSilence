/*
* Author: Brenden
* Contributors: Tyler
* Last Modified: 12/3/2026
* Summary: Weapon Pickups on the ground
* To Do:   N/A
*/
using UnityEngine;

public class weaponOnGround : MonoBehaviour
{
    public BaseWeaponScriptable weapon;

    private bool inRange;
    private bool inPickup;
    private MidRunDataManager MRM;

    private PlayerController player;

    /// <summary>
    /// spawns in the model of the weapon
    /// </summary>
    private void Start()
    {
        if(weapon == null)
        {
            weapon = StaticDataManager.Instance.GetRandomWeapon();
        }
        Instantiate(weapon.weaponModel, this.transform).transform.localScale = new Vector3(20, 20, 20);
    }


    /// <summary>
    /// makes the chest listen to the public events for interaction
    /// </summary>
    private void OnEnable()
    {
        InputPublicEvents.InteractPressed += TryPickup;
        MRM = MidRunDataManager.Instance;
    }

    /// <summary>
    /// Removes the listener to the event call
    /// </summary>
    private void OnDisable()
    {
        InputPublicEvents.InteractPressed -= TryPickup;
    }

    /// <summary>
    /// detects if the player is close enough to interact with the chest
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
    /// detects if the player has left the interaction range
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out var controller))
        {
            inRange = false;
            inPickup = false;
           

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

    /// <summary>
    /// if in range grab try and equip weapon
    /// </summary>
    private void TryPickup()
    {
        if (MRM == null)
        {
            MRM = MidRunDataManager.Instance;
        }
        if (inPickup)
        {
            inPickup = false;
        }
        else
        {
            if (inRange)
            {
                int i = MRM.equippedWeapons.FindIndex(x => x == null);

                if (i >= 0)
                {
                    GenericPublicEvents.EquipWeaponInSlot?.Invoke(i, weapon);
                    Destroy(this.gameObject);
                }
                else
                {
                    inPickup = true;
                    MRM.weaponSwappingContainer = this;
                    UIPublicEvents.UpdateUIManagerStack?.Invoke(UiMenuType.WeaponSwapping);
                }
            }
        }

    }

    /// <summary>
    /// replaces the spawned dropped weapon with this one
    /// </summary>
    /// <param name="i"></param>
    public void ReplaceDroppedWeapon(int i = -1)
    {
        if (inPickup && i != -1)
        {
            Instantiate(StaticDataManager.Instance.WeaponOnGround, transform.position, transform.rotation).GetComponent<weaponOnGround>().weapon = MRM.equippedWeapons[i];
            GenericPublicEvents.EquipWeaponInSlot?.Invoke(i, weapon);
            if (player != null)
                player.InteractableOutOfRange(gameObject);
            Destroy(this.gameObject);
        }
    }

}
