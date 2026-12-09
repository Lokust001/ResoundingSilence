/*
* Author: Tyler
* Contributors: Brenden
* Last Modified: 12/07/2026
* Summary: This service stores all the player's data. May be merged with the midrundatamanager if we feel its redundant
* To Do:   N/A
*/

using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using NaughtyAttributes;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerManager : BaseManager
{
    #region TerotVariables
    //[SerializeField, Foldout("Tarot Variables")] bool MagicianBool;
    [SerializeField, Tooltip("Where the player will stop scaling, in %, base damage is 100"), Foldout("Tarot Variables")] int MagicianMaxDamageBuff;
    [SerializeField, Tooltip("Where the damage buff will be at after the player takes damage, in %, base damage is 100"), Foldout("Tarot Variables")] int MagicianMinDamageBuff;
    [SerializeField, Tooltip("How long between the ticks of buffs, in seconds"), Foldout("Tarot Variables")] float MagicianTimeBetween;
    [SerializeField, Tooltip("How much gets added each tick off time undamaged, in %, no scaling would be 0"), Foldout("Tarot Variables")] int MagicianAmountAdded;
    [HideInInspector] public float MagicianDamageBuff = 1.0f;

    //[SerializeField, Foldout("Tarot Variables")] bool DevilBool;
    [SerializeField, Tooltip("Where the player will stop scaling, in %, base is 100 damage"), Foldout("Tarot Variables")] int DevilMaxDamageBuff;
    [SerializeField, Tooltip("Where the damage buff will be at when hitting the min health missing threshold, in %, base is 100 damage"), Foldout("Tarot Variables")] int DevilMinDamageBuff;
    [SerializeField, Tooltip("what percent health does the player have the max damage boost"), Foldout("Tarot Variables")] int DevilMaxBuffHealthPercent;
    [SerializeField, Tooltip("What percent health does the player have to start giving damage buff"), Foldout("Tarot Variables")] int DevilMinBuffHealthPercent;
    [HideInInspector] public float DevilDamageBuff = 1.0f;

    //[SerializeField, Foldout("Tarot Variables")] bool TowerBool;
    [SerializeField, Tooltip("How much extra damage the player does in %, 100 would be no extra damage"), Foldout("Tarot Variables")] public int TowerDamageOutBuff;
    [SerializeField, Tooltip("How much extra damage the player take in %, 100 would be no extra damage"), Foldout("Tarot Variables")] public int TowerDamageInBuff;

    //[SerializeField, Foldout("Tarot Variables")] bool HermitBool;
    [SerializeField, Tooltip("How much extra damage will the player do Fully Isolated in %, 100 is base damage"), Foldout("Tarot Variables")] int HermitMaxDamageBuff;
    [SerializeField, Tooltip("How much % damage gets removed by every close enemy"), Foldout("Tarot Variables")] int HermitBuffRemovedPerEnemy;
    [SerializeField, Tooltip("How low the damage buff can get in %, 100 is base damage"), Foldout("Tarot Variables")] int HermitMinDamageBuff;
    [HideInInspector] public float HermitDamageBuff = 1.0f;
    List<Enemy> HermitEnemyList = new List<Enemy>();
    #endregion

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

    private enum ValueChange
    {
        ExactValue,
        Multiply
    }

    [SerializeField]
    private Settings settings;


    [ShowIf(nameof(settings), Settings.Health)]
    public float CurrentPlayerHealth;

    [ShowIf(nameof(settings), Settings.Health)]
    public float MaxPlayerHealth;

    private float BaseMaxPlayerHealth;

    [ShowIf(nameof(settings), Settings.Health)]
    public float HealingPotency;

    [ShowIf(nameof(settings), Settings.General)]
    public int Money;

    [SerializeField]
    private GameObject tempDeathMenu;

    [ShowIf(nameof(settings), Settings.Exp)]
    [SerializeField] ValueChange XpNeededIncrease;

    [ShowIf(nameof(settings), Settings.Exp)]
    [SerializeField] ValueChange LvlUpStatIncrease;

    [ShowIf(nameof(settings), Settings.Exp)]
    [SerializeField] private List<LevelUpData> playerLvls = new List<LevelUpData>();

    [ShowIf(nameof(settings), Settings.Exp)]
    [SerializeField] bool capLvl;

    private int playerLvl;

    [ShowIf(nameof(settings), Settings.Exp)]
    public float CurrentPlayerEXP;

    public float ExpNeededToLevelUp;


    public static PlayerManager Instance;

    [SerializeField]
    private PlayerController playerPrefab;

    [HideInInspector]
    public PlayerController player;

    [HideInInspector]
    public List<BaseWeaponAbilityBehaviour> WeaponsGameObjects { get; private set; } = new(2);

    [SerializeField] private float weaponSwapCooldown;

    [HideInInspector] public bool weaponOnePulledOut;
    private bool canSwap;

    #region Stat Buff Interactable Numbers
    private int DamageBuff;
    private int Firerate;
    private int ProjectileSpeed;
    private int MaxHealth;
    private int MoveSpeed;
    private int DashDistance;
    private int AttackSize;
    private int AbilityCooldown;
    #endregion

    #region Temp Buff Variables
    int tempDamageBuff = 0;
    float damageBuffElapsedTime = 0;
    int tempFirerateBuff = 0;
    float firerateBuffElapsedTime = 0;
    int tempMoveSpeedBuff = 0;
    float moveSpeedBuffElapsedTime = 0;
    #endregion

    #region Temp Buff Coroutines

    /// <summary>
    /// Keeps track of how long the temp damage buff should be applied
    /// </summary>
    /// <param name="buffDuration"></param>
    /// <returns></returns>
    IEnumerator DamageBuffDuration(float buffDuration)
    {
        while(damageBuffElapsedTime < buffDuration)
        {
            yield return new WaitForFixedUpdate();
            damageBuffElapsedTime += Time.fixedDeltaTime;
        }

        tempDamageBuff = 0;
        damageBuffElapsedTime = 0;
    }

    /// <summary>
    /// Keeps track of how long the temp fire rate buff should be applied
    /// </summary>
    /// <param name="buffDuration"></param>
    /// <returns></returns>
    IEnumerator FirerateBuffDuration(float buffDuration)
    {
        while (firerateBuffElapsedTime < buffDuration)
        {
            yield return new WaitForFixedUpdate();
            firerateBuffElapsedTime += Time.fixedDeltaTime;
        }

        tempFirerateBuff = 0;
        firerateBuffElapsedTime = 0;
    }

    /// <summary>
    /// Keeps track of how long the temp move speed buff should be applied
    /// </summary>
    /// <param name="buffDuration"></param>
    /// <returns></returns>
    IEnumerator MoveSpeedBuffDuration(float buffDuration)
    {
        while (moveSpeedBuffElapsedTime < buffDuration)
        {
            yield return new WaitForFixedUpdate();
            moveSpeedBuffElapsedTime += Time.fixedDeltaTime;
        }

        tempMoveSpeedBuff = 0;
        moveSpeedBuffElapsedTime = 0;
    }

    #endregion

    /// <summary>
    /// When earning a buff, determines which buff
    /// </summary>
    /// <param name="mRef"></param>
    public void GiveBuff(BuffData bRef)
    {
        switch(bRef.BuffType)
        {
            case BuffData.Buffs.Damage:
                if(bRef.InfiniteBuffDuration)
                {
                    DamageBuff += Mathf.CeilToInt(DamageBuff * ConvertToPercentage(bRef.BuffValuePercentage));
                }
                else
                {
                    tempDamageBuff = Mathf.CeilToInt(DamageBuff * ConvertToPercentage(bRef.BuffValuePercentage));
                    if(damageBuffElapsedTime == 0)
                    {
                        StartCoroutine(DamageBuffDuration(bRef.BuffDuration));
                    }
                    damageBuffElapsedTime = 0;
                }
                break;
            case BuffData.Buffs.AttackSpeed:
                if (bRef.InfiniteBuffDuration)
                {
                    Firerate += Mathf.CeilToInt(Firerate * ConvertToPercentage(bRef.BuffValuePercentage));
                }
                else
                {
                    tempFirerateBuff = Mathf.CeilToInt(Firerate * ConvertToPercentage(bRef.BuffValuePercentage));
                    if(firerateBuffElapsedTime == 0)
                    {
                        StartCoroutine(FirerateBuffDuration(bRef.BuffDuration));
                    }
                    firerateBuffElapsedTime = 0;
                }
                break;
            case BuffData.Buffs.MoveSpeed:
                if (bRef.InfiniteBuffDuration)
                {
                    MoveSpeed += Mathf.CeilToInt(MoveSpeed * ConvertToPercentage(bRef.BuffValuePercentage));
                }
                else
                {
                    tempMoveSpeedBuff = Mathf.CeilToInt(MoveSpeed * ConvertToPercentage(bRef.BuffValuePercentage));
                    if(moveSpeedBuffElapsedTime == 0)
                    {
                        StartCoroutine(MoveSpeedBuffDuration(bRef.BuffDuration));
                    }
                    moveSpeedBuffElapsedTime = 0;
                }
                break;
        }
    }

    /// <summary>
    /// Stores the data that the player gets from the buff object and then sends it to the weapons
    /// </summary>
    /// <param name="value"></param>
    /// <param name="StatChange"></param>
    public void GetBuffObject(int value, BuffObject.PermStatBuff StatChange)
    {
        switch (StatChange)
        {
            case BuffObject.PermStatBuff.none:
                break;
            case BuffObject.PermStatBuff.Damage:
                DamageBuff += value;
                foreach (BaseWeaponAbilityBehaviour i in WeaponsGameObjects)
                {
                    if (i != null)
                    {
                        i.weaponStats.GetBIchange(DamageBuff + tempDamageBuff, StatChange);
                    }
                }
                break;
            case BuffObject.PermStatBuff.FireRate:
                Firerate += value;
                foreach (BaseWeaponAbilityBehaviour i in WeaponsGameObjects)
                {
                    if (i != null)
                    {
                        i.weaponStats.GetBIchange(Firerate - tempFirerateBuff, StatChange);
                    }
                }
                break;
            case BuffObject.PermStatBuff.ProjectileSpeed:
                ProjectileSpeed += value;
                foreach (BaseWeaponAbilityBehaviour i in WeaponsGameObjects)
                {
                    if (i != null)
                    {
                        i.weaponStats.GetBIchange(ProjectileSpeed, StatChange);
                    }
                }
                break;
            case BuffObject.PermStatBuff.MaxHealth:
                MaxPlayerHealth += value;
                ChangePlayerHealth(value);
                break;
            case BuffObject.PermStatBuff.MovementSpeed:
                MoveSpeed += value;
                foreach (BaseWeaponAbilityBehaviour i in WeaponsGameObjects)
                {
                    if (i != null)
                    {
                        i.weaponStats.GetBIchange(MoveSpeed + tempMoveSpeedBuff, StatChange);
                    }
                }
                break;
            case BuffObject.PermStatBuff.DashDistance:
                DashDistance += value;
                foreach (BaseWeaponAbilityBehaviour i in WeaponsGameObjects)
                {
                    if (i != null)
                    {
                        i.weaponStats.GetBIchange(DashDistance, StatChange);
                    }
                }
                break;
            case BuffObject.PermStatBuff.AttackSize:
                AttackSize += value;
                foreach (BaseWeaponAbilityBehaviour i in WeaponsGameObjects)
                {
                    if (i != null)
                    {
                        i.weaponStats.GetBIchange(AttackSize, StatChange);
                    }
                }
                break;
            case BuffObject.PermStatBuff.AbilityCooldown:
                AbilityCooldown = Mathf.CeilToInt(AbilityCooldown * ((100 - value) / 100f)); 
                foreach (BaseWeaponAbilityBehaviour i in WeaponsGameObjects)
                {
                    if (i != null)
                    {
                        i.weaponStats.GetBIchange(AbilityCooldown, StatChange);
                    }
                }
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// gets called when player manager is set up so connect the hermit event up
    /// </summary>
    public void connectHermit()
    {
        PlayerManager.Instance.player.HermitTrigger.PlayerTriggerActivated += CalculateHermit;
        if (MidRunDataManager.Instance.IsTarotEnabled(TarotCardType.Hermit))
        {
            CalculateHermit(null, false);
        }
    }

    public override async Awaitable DeconstructManager()
    {
        await base.DeconstructManager();

        player.HermitTrigger.PlayerTriggerActivated -= CalculateHermit;
        Destroy(player.gameObject);
        if (WeaponsGameObjects[1] != null)
            Destroy(WeaponsGameObjects[1].gameObject);
        WeaponsGameObjects[1] = null;
        Destroy(WeaponsGameObjects[0].gameObject);
        WeaponsGameObjects[0] = null;

        Money = 0;

        MaxPlayerHealth = BaseMaxPlayerHealth;

        CurrentPlayerHealth = MaxPlayerHealth;
        playerLvl = 1;
        ExpNeededToLevelUp = playerLvls[playerLvl - 1].ExpToLevelUp;

        await Task.CompletedTask;
    }

    /// <summary>
    /// inits the manager and sets up public events
    /// </summary>
    /// <returns></returns>
    public async override Awaitable InitManager()
    {
        await base.InitManager();

        WeaponsGameObjects.Add(null);
        WeaponsGameObjects.Add(null);
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }


        BaseMaxPlayerHealth = MaxPlayerHealth;

        CurrentPlayerHealth = MaxPlayerHealth;
        playerLvl = 1;
        ExpNeededToLevelUp = playerLvls[playerLvl - 1].ExpToLevelUp;

        await SetUpPublicEvents();
    }

    /// <summary>
    /// subscribes to all the public events 
    /// </summary>
    /// <returns></returns>
    private async Awaitable SetUpPublicEvents()
    {
        InputPublicEvents.SwapWeaponPressed += swapWeapon;
        GenericPublicEvents.StartGamePressed += SpawnPlayer;
        GenericPublicEvents.EquipWeaponInSlot += spawnNewWeapon;

        weaponOnePulledOut = true;
        canSwap = true;
        DamageBuff = 100;
        Firerate = 100;
        ProjectileSpeed = 100;
        MaxHealth = 100;
        MoveSpeed = 100;
        DashDistance = 100;
        AttackSize = 100;
        AbilityCooldown = 100;

        if (MidRunDataManager.Instance.IsTarotEnabled(TarotCardType.Magician))
        {
            StartCoroutine(Magician());
        }

        await Task.CompletedTask;
    }

    /// <summary>
    /// unsubscribes from public events
    /// </summary>
    private void OnDestroy()
    {
        GenericPublicEvents.StartGamePressed -= SpawnPlayer;
        InputPublicEvents.SwapWeaponPressed -= swapWeapon;
        GenericPublicEvents.EquipWeaponInSlot -= spawnNewWeapon;
    }

    /// <summary>
    /// set the weapon to true that should be true
    /// </summary>
    private void swapWeapon()
    {
        if (WeaponsGameObjects[1] != null && canSwap)
        {
            weaponOnePulledOut = !weaponOnePulledOut;
            if (weaponOnePulledOut)
            {
                WeaponsGameObjects[0].EnableWeapon();
                WeaponsGameObjects[1].DisableWeapon();
                GenericPublicEvents.SetCurrentWeapon?.Invoke(WeaponsGameObjects[0]);
            }
            else
            {
                WeaponsGameObjects[0].DisableWeapon();
                WeaponsGameObjects[1].EnableWeapon();
                GenericPublicEvents.SetCurrentWeapon?.Invoke(WeaponsGameObjects[1]);
            }
            StartCoroutine(WeaponSwapCooldown());
        }
    }

    /// <summary>
    /// Spawns in the weapon prefab when you pick up a new weapon
    /// </summary>
    public void spawnNewWeapon(int index, BaseWeaponScriptable scriptable)
    {
        if (WeaponsGameObjects[index] != null)
            Destroy(WeaponsGameObjects[index].gameObject);
        GameObject weapon = Instantiate(scriptable.weaponBehavPrefab, player.weaponSpawnLoaction.transform.position, player.transform.rotation, player.transform);
        weapon.GetComponent<BaseWeaponBehaviour>().ThisWeaponData = scriptable;
        MidRunDataManager.Instance.equippedWeapons[index] = scriptable;
        WeaponsGameObjects[index] = weapon.GetComponent<BaseWeaponAbilityBehaviour>();
        WeaponsGameObjects[index].weaponStats.GetBIchange(AbilityCooldown, BuffObject.PermStatBuff.AbilityCooldown);
        WeaponsGameObjects[index].weaponStats.GetBIchange(AttackSize, BuffObject.PermStatBuff.AttackSize);
        WeaponsGameObjects[index].weaponStats.GetBIchange(DashDistance, BuffObject.PermStatBuff.DashDistance);
        WeaponsGameObjects[index].weaponStats.GetBIchange(MoveSpeed, BuffObject.PermStatBuff.MovementSpeed);
        WeaponsGameObjects[index].weaponStats.GetBIchange(ProjectileSpeed, BuffObject.PermStatBuff.ProjectileSpeed);
        WeaponsGameObjects[index].weaponStats.GetBIchange(DamageBuff, BuffObject.PermStatBuff.Damage);
        WeaponsGameObjects[index].weaponStats.GetBIchange(Firerate, BuffObject.PermStatBuff.FireRate);
        if (index == 0 && !weaponOnePulledOut)
        {
            WeaponsGameObjects[0].DisableWeapon();
            WeaponsGameObjects[0].weaponModel.SetActive(false);
        }
        else if (index == 1 && weaponOnePulledOut)
        {
            WeaponsGameObjects[1].weaponModel.SetActive(false);
            WeaponsGameObjects[1].DisableWeapon();
        }
        else
        {
            weapon.GetComponent<BaseWeaponAbilityBehaviour>().activeWeapon = true;
            GenericPublicEvents.SetCurrentWeapon?.Invoke(WeaponsGameObjects[index]);
        }
    }

    /// <summary>
    /// make it so the player can't switch too much
    /// </summary>
    /// <returns></returns>
    private IEnumerator WeaponSwapCooldown()
    {
        canSwap = false;
        yield return new WaitForSecondsRealtime(weaponSwapCooldown);
        canSwap = true;
    }

    /// <summary>
    /// spawns in the player prefab
    /// </summary>
    private void SpawnPlayer()
    {
        if (player != null)
        {
            //Destroy(player.gameObject);
        }
        player = Instantiate(playerPrefab,
                             MapManager.Instance.spawnedMap.PlayerSpawnpoint.position,
                             Quaternion.identity,
                             transform);
        WeaponsGameObjects[0] = player.GetComponentInChildren<BaseWeaponAbilityBehaviour>();
        WeaponsGameObjects[0].activeWeapon = true;
        WeaponsGameObjects[0].startingWeapon = true;
        GenericPublicEvents.PlayerSpawnedIn?.Invoke(player);
        connectHermit();
    }

    /// <summary>
    /// Used to heal the player while using the healing potency that you can get from buttons
    /// </summary>
    /// <param name="amountToChange"></param>
    public void ChangePlayerHealth(int amountToChange)
    {
        if (amountToChange == 0)
        {
            return;
        }

        if (amountToChange < 0)
        {
            AudioManager.Instance.PlayOneShot(FMODEvents.Instance.TakeDamage);
            if (MidRunDataManager.Instance.IsTarotEnabled(TarotCardType.Magician))
                MagicianDamageBuff = (float)MagicianMinDamageBuff / 100;
            foreach (var i in MidRunDataManager.Instance.WeaponStats)
            {
                if (i != null)
                {
                    i.MagicianDamageBuff = MagicianDamageBuff;
                    i.sendWeaponMods();
                }

            }
        }

        if (amountToChange > 0)
        {
            //ceil cus we are healing the player
            amountToChange = Mathf.CeilToInt(HealingPotency * amountToChange);
            AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Heal);
        }

        CurrentPlayerHealth += amountToChange;

        if (CurrentPlayerHealth <= 0)
        {
            InputManager.Instance.DisablePlayerInputs();
        }

        if (CurrentPlayerHealth / MaxPlayerHealth < DevilMinBuffHealthPercent / 100f && MidRunDataManager.Instance.IsTarotEnabled(TarotCardType.Devil))
        {
            if (CurrentPlayerHealth / MaxPlayerHealth < DevilMaxBuffHealthPercent / 100f)
            {
                DevilDamageBuff = (float)DevilMaxDamageBuff / 100f;
            }
            else
            {
                float differanceBetweenminandmaxbuff = DevilMaxDamageBuff - DevilMinDamageBuff;
                float differanceBetweenminandmaxhealth = DevilMaxBuffHealthPercent - DevilMinBuffHealthPercent;
                float CurrentPlayerHealthpercent = CurrentPlayerHealth / MaxPlayerHealth;

                float percentHealth = CurrentPlayerHealthpercent - DevilMinBuffHealthPercent;
                float percentBuff = percentHealth / differanceBetweenminandmaxhealth;
                float buffamount = percentBuff * differanceBetweenminandmaxbuff;
                DevilDamageBuff = (float)(Mathf.CeilToInt(DevilMinDamageBuff + buffamount) / 100f);
                foreach (var i in MidRunDataManager.Instance.WeaponStats)
                {
                    if (i != null)
                    {
                        i.DevilDamageBuff = DevilDamageBuff;
                        i.sendWeaponMods();
                    }
                }
            }
        }
        else
        {
            DevilDamageBuff = 1;
            foreach (var i in MidRunDataManager.Instance.WeaponStats)
            {
                if (i != null)
                {
                    i.DevilDamageBuff = DevilDamageBuff;
                    i.sendWeaponMods();
                }
            }
        }
        if (CurrentPlayerHealth >= MaxPlayerHealth)
        {
            CurrentPlayerHealth = MaxPlayerHealth;
        }
        UIPublicEvents.UpdatePlayerHealthSlider?.Invoke();
    }


    /// <summary>
    /// temporary function
    /// </summary>
    public void KillPlayer()
    {
        UIPublicEvents.UpdateUIManagerStack?.Invoke(UiMenuType.WinLoseScreen);
    }

    /// <summary>
    /// Used to gain XP after defeating an enemy
    /// </summary>
    /// <param name="xpAmount"></param>
    public void GainXP(int xpAmount)
    {
        if (playerLvl >= playerLvls.Count && capLvl)
        {
            return;
        }

        CurrentPlayerEXP += xpAmount;

        if (CurrentPlayerEXP >= ExpNeededToLevelUp)
        {
            CurrentPlayerEXP -= ExpNeededToLevelUp;

            if (playerLvl < playerLvls.Count)
            {
                ++playerLvl;
                AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Levelup);
            }

            ExpNeededToLevelUp = XpNeededIncrease == ValueChange.ExactValue ? playerLvls[playerLvl - 1].ExpToLevelUp : ExpNeededToLevelUp + Mathf.FloorToInt(ExpNeededToLevelUp * ConvertToPercentage(playerLvls[playerLvl - 1].ExpToLevelUp));
            //level up player. This will probably need to move to the health bar controller so
            //the player levels up when the bar reaches full as opposed to before

            foreach (StatIncreaseTypes i in playerLvls[playerLvl - 1].LevelUpStats)
            {
                //If lvl up should affect other stats, add to switch statement
                switch (i.StatType)
                {
                    case StatIncreaseTypes.Stats.Health:
                        float sIncrease = LvlUpStatIncrease == ValueChange.ExactValue ? i.StatChange : Mathf.CeilToInt(MaxPlayerHealth * ConvertToPercentage(i.StatChange));
                        MaxPlayerHealth += sIncrease;
                        CurrentPlayerHealth += sIncrease;
                        break;
                }
            }

            UIPublicEvents.UpdatePlayerHealthSlider?.Invoke();
            UIPublicEvents.UpdateCollectionBanner?.Invoke("Level Up!");
        }

        UIPublicEvents.UpdatePlayerEXPSlider?.Invoke();
    }


    /// <summary>
    /// runs as often as set and adds damage to the player
    /// </summary>
    /// <returns></returns>
    private IEnumerator Magician()
    {
        while (MidRunDataManager.Instance.IsTarotEnabled(TarotCardType.Magician))
        {
            MagicianDamageBuff += (float)MagicianAmountAdded / 100;
            if (MagicianDamageBuff > (float)MagicianMaxDamageBuff / 100)
            {
                MagicianDamageBuff = (float)MagicianMaxDamageBuff / 100;
            }
            foreach (var i in MidRunDataManager.Instance.WeaponStats)
            {
                if (i != null)
                {
                    i.MagicianDamageBuff = MagicianDamageBuff;
                    i.sendWeaponMods();
                }
            }
            yield return new WaitForSecondsRealtime(MagicianTimeBetween);
        }
        yield return null;
    }

    /// <summary>
    /// takes in how many enemies are near by and calculates damage buffs accordingly
    /// </summary>
    /// <param name="AmountOfEnemies"></param>
    public void CalculateHermit(Enemy enemy, bool enter)
    {
        if (MidRunDataManager.Instance.IsTarotEnabled(TarotCardType.Hermit))
        {
            if (enter)
            {
                if (enemy != null && !HermitEnemyList.Contains(enemy))
                {
                    HermitEnemyList.Add(enemy);
                }
            }
            else
            {
                if (enemy != null && HermitEnemyList.Contains(enemy))
                {
                    HermitEnemyList.Remove(enemy);
                }
            }

            HermitDamageBuff = (HermitMaxDamageBuff - (HermitEnemyList.Count * HermitBuffRemovedPerEnemy)) / 100f;
            if (HermitDamageBuff < HermitMinDamageBuff / 100f)
            {
                HermitDamageBuff = HermitMinDamageBuff / 100f;
            }
            foreach (var i in MidRunDataManager.Instance.WeaponStats)
            {
                if (i != null)
                {
                    i.HermitDamageBuff = HermitDamageBuff;
                    i.sendWeaponMods();
                }
            }
        }
        else
        {
            HermitDamageBuff = 1.0f;
            foreach (var i in MidRunDataManager.Instance.WeaponStats)
            {
                if (i != null)
                {
                    i.HermitDamageBuff = HermitDamageBuff;
                    i.sendWeaponMods();
                }
            }
        }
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

}
