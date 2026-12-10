/*
* Author: Dalsten Yan
* Contributors: Brenden
* Last Modified: 12/04/2026
* Summary: Spawner for spawning enemies in waves
*/
using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyWaveSpawner : BaseSpawner
{
    [SerializeField]
    private float timeBetweenWaves = 0.5f;

    [SerializeField]
    private float timeBetweenEnemySpawns = 0.15f;

    [SerializeField]
    private int enemyScaleValue;

    [SerializeField]
    private GameObject finalEncounterWalls;

    [SerializeField]
    private List<EnemyGroup> enemyWaves;

    private Stack<EnemyGroup> enemyWavesStack;

    [SerializeField]
    private Canvas displayCanvas;

    [SerializeField]
    private TMP_Text enemiesLeftText;

    private bool playerInInteractRange;

    private Coroutine endEncounterRef;

    private PlayerController player;

    //[SerializeField, Header("[Debug] Current Wave Enemies")]
    //private List<GameObject> waveEnemies;

    /// <summary>
    /// Preliminary checking and grabbing of variables
    /// </summary>
    private void Start()
    {

        //For stack functionality
        enemyWaves.Reverse();

        InputPublicEvents.InteractPressed += AttemptEndEncounterInteraction;
        GenericPublicEvents.RestartGame += RestartEndEncounter;
    }

    /// <summary>
    /// Listens to enemy death to know when to progress enemies left
    /// </summary>
    /// <param name="enemy"></param>
    private void MonitorEnemyWaves(BaseEnemyScriptable enemy)
    {
        activeEnemies.RemoveAll(x => x.IsDead);
        enemiesLeftText.text = "Enemies Left:\n" + activeEnemies.Count;

        if (activeEnemies.Count <= 0 && endEncounterRef != null)
        {
            endEncounterRef = StartCoroutine(CurrentWaveFinished());
        }
    }

    /// <summary>
    /// Handles logic for resetting the end encounter if the player dies mid-encounter
    /// </summary>
    private void RestartEndEncounter()
    {
        if (endEncounterRef == null)
            return;
        GenericPublicEvents.EnemyDies -= MonitorEnemyWaves;
        StopCoroutine(endEncounterRef);
        endEncounterRef = null;
        activeEnemies.RemoveAll(enemy =>
        {
            Destroy(enemy.gameObject);
            return true;
        });

    }

    /// <summary>
    /// Set range flag to true when player is nearby
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out var player))
        {
            playerInInteractRange = true;
            if (endEncounterRef == null)
            {
                this.player = player;
                player.InteractableNowInRange(gameObject);
            }
        }
    }

    /// <summary>
    /// Set range flag to false when player isn't nearby
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out var player))
        {
            player.InteractableOutOfRange(gameObject);
            playerInInteractRange = false;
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
    /// Called when the player presses the interact key, only calls end encounter under specific circumstances
    /// </summary>
    public void AttemptEndEncounterInteraction()
    {
        if (playerInInteractRange && endEncounterRef == null)
        {
            playerInInteractRange = false;
            StartFinalEncounter();
        }
    }

    [Button("Manual Start Final Encounter")]

    /// <summary>
    /// Method to start the final encounter
    /// </summary>
    public void StartFinalEncounter()
    {
        if (finalEncounterWalls)
            finalEncounterWalls.SetActive(true);
        displayCanvas.enabled = true;
        GenericPublicEvents.EnemyDies += MonitorEnemyWaves;
        player?.InteractableOutOfRange(gameObject);
        enemyWavesStack = new Stack<EnemyGroup>(enemyWaves);
        endEncounterRef = StartCoroutine(SpawnNextWave());
    }

    /// <summary>
    /// Coroutine that repeatedly spawns enemies, ensuring to stagger them
    /// </summary>
    /// <returns></returns>
    private IEnumerator SpawnNextWave()
    {
        var currentWaveList = enemyWavesStack.Pop().enemies;

        enemiesLeftText.text = "Enemies Left:\n" + currentWaveList.Count;

        for (int i = 0; i < currentWaveList.Count; i++)
        {
            Enemy currentEnemy = Instantiate(currentWaveList[i], spawnLocations[i].position, Quaternion.identity).GetComponent<Enemy>();
            activeEnemies.Add(currentEnemy);
            if (debugEnemyHealth)
                currentEnemy.debuggingBehavior.enabled = true;
            currentEnemy.ScaleEnemy(enemyScaleValue);
            currentEnemy.EnableEnemy();

            yield return new WaitForSeconds(timeBetweenEnemySpawns);
        }
    }

    /// <summary>
    /// Handles loop logic for the enemy waves
    /// </summary>
    /// <returns></returns>
    private IEnumerator CurrentWaveFinished()
    {
        if (enemyWavesStack.Count <= 0)
        {
            EndGame();
            yield break;
        }

        yield return new WaitForSeconds(timeBetweenWaves);
        endEncounterRef = StartCoroutine(SpawnNextWave());
    }

    /// <summary>
    /// End game method
    /// </summary>
    public void EndGame()
    {
        PlayerManager.Instance.KillPlayer();
    }
}
