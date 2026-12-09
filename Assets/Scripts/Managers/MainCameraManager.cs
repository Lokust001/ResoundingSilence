/*
* Author: Tyler
* Contributors: Brenden
* Last Modified: 12/3/2026
* Summary: This service controls the main camera
* To Do:   N/A
*/

using System.Collections;
using System.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;

public class MainCameraManager : BaseManager
{
    public static MainCameraManager Instance;

    [SerializeField]
    private Camera mainCam;
    [SerializeField]
    private CinemachineCamera FollowPlayercinemachine;
    [HideInInspector] public Camera camInstance;
    [HideInInspector] public CinemachineCamera followPlayerCinemachineInstance;
    
    /*[HideInInspector]*/ public Vector3 CamOffset;

    private Transform player;
    private Coroutine followingCoroutine;

    /// <summary>
    /// initializes the manager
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

        await SetUpPublicEvents();
        await SpawnCamera();
    }

    public override async Awaitable DeconstructManager()
    {
        await base.DeconstructManager();

        await Task.CompletedTask;
    }

    /// <summary>
    /// spawns in the camera object and sets the offset
    /// </summary>
    /// <returns></returns>
    private async Awaitable SpawnCamera()
    {
        camInstance = Instantiate(mainCam, transform);
        followPlayerCinemachineInstance = Instantiate(FollowPlayercinemachine, transform).GetComponent<CinemachineCamera>();
        CamOffset = followPlayerCinemachineInstance.transform.localPosition;

        if (AppManager.Instance.EnableTestingMode && FindAnyObjectByType<PlayerController>() != null)
        {
            AttachCamToPlayer(FindAnyObjectByType<PlayerController>());
        }

        await Task.CompletedTask;
    }

    /// <summary>
    /// enables the public events
    /// </summary>
    /// <returns></returns>
    private async Awaitable SetUpPublicEvents()
    {
        GenericPublicEvents.PlayerSpawnedIn += AttachCamToPlayer;

        await Task.CompletedTask;
    }

    /// <summary>
    /// unsubscribes from public events
    /// </summary>
    private void OnDestroy()
    {
        GenericPublicEvents.PlayerSpawnedIn -= AttachCamToPlayer;
    }

    /// <summary>
    /// sets the camera to move with the player
    /// </summary>
    /// <param name="player"></param>
    /// <exception cref="System.Exception"></exception>
    private void AttachCamToPlayer(PlayerController player)
    {
        if (player == null)
        {
            throw new System.Exception("Cant follow player if theres no player");
        }

        this.player = player.transform;

        followPlayerCinemachineInstance.Follow = this.player;
    }

    /// <summary>
    /// has the camera stop following the player
    /// </summary>
    public void stopFollow()
    {
        followPlayerCinemachineInstance.Follow = null;
    }

    /// <summary>
    /// reattach the camera to the player
    /// </summary>
    public void startFollow()
    {
        AttachCamToPlayer(player.gameObject.GetComponent<PlayerController>());
    }

    /// <summary>
    /// Moves the camera to a given position and rotation
    /// </summary>
    /// <param name="camPos"></param>
    /// <param name="rotation"></param>
    public void MoveCam(Vector3 camPos, Quaternion rotation)
    {
        followPlayerCinemachineInstance.ForceCameraPosition(camPos, rotation);
    }
}
