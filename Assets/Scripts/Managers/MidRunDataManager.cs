/*
* Author: Tyler
* Contributors: Brenden, Brad Dixon
* Last Modified: 12/7/2026
* Summary: This is a database that will hold all of the data needed mid run.
* To Do:   N/A
*/

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NaughtyAttributes;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

[System.Serializable]
public struct LevelUpData
{
    public float ExpToLevelUp;
    public List<StatIncreaseTypes> LevelUpStats;
}

[System.Serializable]
public struct StatIncreaseTypes
{
    public enum Stats
    {
        Health
    }

    public Stats StatType;
    public float StatChange;
}


public class MidRunDataManager : BaseManager
{
    private enum Settings
    {
        None,
        General,
        GeneralPlayer,
        Pins,
        Exp,
        Health,
        Dash
    }

    private Dictionary<TarotCardType, bool> EnabledTarotCards;


    [SerializeField]
    private Settings settings;

    public static MidRunDataManager Instance;

    [SerializeField]
    [ShowIf(nameof(settings), Settings.Pins)]
    public List<PinScriptable> PinScriptableObjects;


    public List<PinScriptable> pinInventory { get; private set; } = new();

    public List<BaseWeaponScriptable> equippedWeapons { get; private set; } = new(2);

    public List<WeaponStatBuffs> WeaponStats { get; private set; } = new(2);

    [HideInInspector]
    public weaponOnGround weaponSwappingContainer;

    [SerializeField]
    private bool EnableTestingMode;

    [SerializeField, ShowIf(nameof(EnableTestingMode))]
    private List<PinScriptable> testingPinInventory = new();



    /// <summary>
    /// Debug statement so i can see the contents of the enabledtarotcards dictionary
    /// </summary>
    [Button]
    void LogDict()
    {
        string retStr = "";
        foreach (TarotCardType type in EnabledTarotCards.Keys)
        {
            retStr += $"Element {type}: {EnabledTarotCards[type]}\n";
        }
        Debug.Log(retStr);
    }

    /// <summary>
    /// initializes the manager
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

        WeaponStats.Add(null);
        WeaponStats.Add(null);

        pinInventory.Clear();
        if (EnableTestingMode && testingPinInventory.Count > 0)
        {
            foreach (PinScriptable pin in testingPinInventory)
            {
                pinInventory.Add(pin.CreateNonRefCopy<PinScriptable>());
            }
        }

        SetUpTarotDict();
        UnequipAllWeapons();

        GenericPublicEvents.EquipWeaponInSlot += EquipWeaponInSlot;
        await Task.CompletedTask;
    }

    public override async Awaitable DeconstructManager()
    {
        await base.DeconstructManager();

        pinInventory.Clear();

        UnequipAllWeapons();

        SetUpTarotDict();

        await Task.CompletedTask;
    }

    /// <summary>
    /// sets up all the values in the tarot dictionary
    /// </summary>
    public void SetUpTarotDict()
    {
        EnabledTarotCards = new();

        for (int i = 0; i < System.Enum.GetValues(typeof(TarotCardType)).Length; i++)
        {
            EnabledTarotCards.Add((TarotCardType)i, false);
        }
    }

    /// <summary>
    /// gets all the weaponStatBuffs that are on the weapons
    /// </summary>
    public void getWeaponStats()
    {
        foreach (var statbuff in GameObject.FindObjectsByType<WeaponStatBuffs>())
        {
            if (equippedWeapons[0] == statbuff.weaponScriptable)
            {
                WeaponStats[0] = statbuff;
            }
            if (equippedWeapons[1] == statbuff.weaponScriptable)
            {
                WeaponStats[1] = statbuff;
            }
        }
        if (IsTarotEnabled(TarotCardType.Tower))
        {
            foreach (var stats in WeaponStats)
            {
                if (stats != null)
                {
                    stats.TowerDamageBuff = (float)PlayerManager.Instance.TowerDamageOutBuff / 100;
                    stats.TowerDamageResistance = (float)PlayerManager.Instance.TowerDamageOutBuff / 100;
                }
            }
        }
        if (IsTarotEnabled(TarotCardType.Hermit))
        {
            foreach (var stats in WeaponStats)
            {
                if (stats != null)
                    stats.HermitDamageBuff = PlayerManager.Instance.HermitDamageBuff;
            }
        }
        if (IsTarotEnabled(TarotCardType.Devil))
        {
            foreach (var stats in WeaponStats)
            {
                if (stats != null)
                    stats.DevilDamageBuff = PlayerManager.Instance.DevilDamageBuff;
            }
        }
        if (IsTarotEnabled(TarotCardType.Magician))
        {
            foreach (var stats in WeaponStats)
            {
                if (stats != null)
                    stats.MagicianDamageBuff = PlayerManager.Instance.MagicianDamageBuff;
            }
        }
    }

    /// <summary>
    /// removes a specific pin from the inventory at the provided id
    /// </summary>
    /// <param name="id"></param>
    /// <returns>the pin that got removed</returns>
    public PinScriptable RemovePinFromInventory(int id)
    {
        if (id < 0 || id >= pinInventory.Count)
        {
            Debug.Log("Tried to remove a pin at an invalid id");
            return null;

        }

        PinScriptable tempPin = pinInventory[id];
        pinInventory.RemoveAt(id);
        return tempPin;
    }

    /// <summary>
    /// removes a pin from the inventory given the specific pin to remove
    /// </summary>
    /// <param name="pin"></param>
    /// <returns>the pin that got removed</returns>
    public PinScriptable RemovePinFromInventory(PinScriptable pin)
    {
        if (!pinInventory.Contains(pin))
        {
            Debug.Log("Tried to remove a pin from the inventory that doesnt exist");
            return null;
        }

        return RemovePinFromInventory(pinInventory.IndexOf(pin));

    }

    /// <summary>
    /// adds a pin to the inventory
    /// </summary>
    /// <param name="pin"></param>
    /// <returns>the id of the pin it just added</returns>
    public int AddPinToInventory(PinScriptable pin)
    {
        pinInventory.Add(pin);
        UIPublicEvents.InventoryUpdated?.Invoke();
        UIPublicEvents.UpdateCollectionBanner?.Invoke(pin.PinName);
        return pinInventory.Count - 1;
    }

    /// <summary>
    /// Equips a given weapon in a specific slot
    /// </summary>
    /// <param name="slot"></param>
    /// <param name="weapon"></param>
    public void EquipWeaponInSlot(int slot, BaseWeaponScriptable weapon)
    {
        if (slot < 0 || slot >= equippedWeapons.Count)
        {
            return;
        }
        if (equippedWeapons[slot] == null)
        {
            equippedWeapons[slot] = weapon;
            getWeaponStats();
        }
        else
        {
            Debug.Log($"Equipped weapon slot {slot} is swapping " +
                $"{equippedWeapons[slot].WeaponName} for {equippedWeapons[slot].WeaponName}");
        }

    }

    /// <summary>
    /// Unequips a given weapon in a specific slot
    /// </summary>
    /// <param name="slot"></param>
    /// <returns></returns>
    public BaseWeaponScriptable UnequipWeapon(int slot)
    {
        if (slot < 0 || slot >= equippedWeapons.Count)
        {
            return null;
        }

        BaseWeaponScriptable temp = equippedWeapons[slot];
        equippedWeapons[slot] = null;
        return temp;
    }

    /// <summary>
    /// unequips every weapon
    /// </summary>
    public void UnequipAllWeapons()
    {
        equippedWeapons.Clear();
        equippedWeapons.Add(null);
        equippedWeapons.Add(null);

        WeaponStats.Clear();
        WeaponStats.Add(null);
        WeaponStats.Add(null);
    }


    /// <summary>
    /// currently just picks a random PinScriptable to be set, can be swiched to add other types of randomness like legendary pins or if certain drops would be specifically a vitality pin, temp for the time being
    /// </summary>
    /// <returns></returns>
    public PinScriptable PickDroppedPin()
    {
        return PinScriptableObjects[Random.Range(0, PinScriptableObjects.Count)];
    }

    /// <summary>
    /// Converts the inspector variable to it's percentage value if it isn't already a percent
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    protected float ConvertToPercentage(float value)
    {
        return value >= 1 ? value / 100 : value;
    }

    /// <summary>
    /// returns if the player has the tarot card enabled or not
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public bool IsTarotEnabled(TarotCardType type)
    {
        if (EnabledTarotCards == null || EnabledTarotCards.Count <= 0)
        {
            EnabledTarotCards = new();
        }


        if (!EnabledTarotCards.ContainsKey(type))
        {
            EnabledTarotCards.Add(type, false);
        }

        return EnabledTarotCards[type];
    }

    /// <summary>
    /// enables a tarot card
    /// </summary>
    /// <param name="type"></param>
    public void EnableTarotCard(TarotCardType type = TarotCardType.None)
    {
        if (type == TarotCardType.None)
        {
            return;
        }

        if (EnabledTarotCards == null || EnabledTarotCards.Count <= 0)
        {
            EnabledTarotCards = new();
        }


        if (!EnabledTarotCards.ContainsKey(type))
        {
            EnabledTarotCards.Add(type, true);
        }
        else
        {
            EnabledTarotCards[type] = true;
        }
    }

    /// <summary>
    /// returns the list of enabled tarot cards
    /// </summary>
    /// <returns></returns>
    public List<TarotCardType> GetEnabledTarotCards()
    {
        return EnabledTarotCards.Where(x => x.Value == true).Select(x => x.Key).ToList();
    }
}

public enum TarotCardType
{
    None,
    Magician,
    Chariot,
    Hermit,
    Devil,
    Tower
}
