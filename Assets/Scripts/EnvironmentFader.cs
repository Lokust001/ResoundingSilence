/******************************************************************************
 * Author: Dalsten Yan
 * Contributors:
 * Last Modified: 12/09/2026
 * Brief: Handles making objects transparent
 * TODO:
 * ***************************************************************************/
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnvironmentFader : MonoBehaviour
{
    private PlayerController playerTransformRef;

    private Coroutine activeFader;

    private bool shouldBeFading;

    [SerializeField]
    private LayerMask fadeableLayers;

    [SerializeField]
    private float fadeRaycastThickness = 2.0f;

    private readonly RaycastHit[] hitObjects = new RaycastHit[6];
    private readonly Dictionary<TransparentEnvironment, bool> fadeableEnvironmentFlags = new();

    /// <summary>
    /// Attach the acquisition of player transform to when the player spawns in
    /// </summary>
    private void OnEnable()
    {
        GenericPublicEvents.PlayerSpawnedIn += GetPlayerTransform;
        GenericPublicEvents.RestartGame += StopCameraRaycast;
    }

    /// <summary>
    /// Gets a reference to the PlayerController for transform purposes
    /// </summary>
    /// <param name="player"></param>
    private void GetPlayerTransform(PlayerController player)
    {
        //GenericPublicEvents.PlayerSpawnedIn -= GetPlayerTransform;
        playerTransformRef = player;
        shouldBeFading = true;
        activeFader = StartCoroutine(CameraRaycast());
    }

    /// <summary>
    /// Manually stop camera raycast on returning to main menu
    /// </summary>
    private void StopCameraRaycast() 
    {
        shouldBeFading = false;
        StopCoroutine(activeFader);
        activeFader = null;
        foreach (var kvp in fadeableEnvironmentFlags)
        {
            kvp.Key.StopAllCoroutines();
        }
        fadeableEnvironmentFlags.Clear();
    }

    /// <summary>
    /// Detach the acquisition of player transform to when the player spawns in
    /// </summary>
    private void OnDestroy()
    {
        GenericPublicEvents.PlayerSpawnedIn -= GetPlayerTransform;
        GenericPublicEvents.RestartGame -= StopCameraRaycast;
    }

    /// <summary>
    /// Constantly repeating coroutine that makes fadeable objects fade when the player is in front of them
    /// </summary>
    /// <returns></returns>
    private IEnumerator CameraRaycast()
    {
        Stack<TransparentEnvironment> playerObscuringObjects = new();
        Stack<TransparentEnvironment> targetsToRemove = new();

        while (shouldBeFading)
        {
            //Calculate the direction of the player from the camera
            Vector3 directionOfPlayer = playerTransformRef.transform.position - transform.position;

            //Cast a sphere and store it in hitObjects, then record the number of valid targets
            int validTargets = Physics.SphereCastNonAlloc(transform.position, 
                fadeRaycastThickness, directionOfPlayer.normalized, hitObjects, 
                directionOfPlayer.magnitude, fadeableLayers);

            //For each valid target;
            for (int i = 0; i < validTargets; i++)
            {
                //Try to get a collider from the RaycastHit (failsafe)
                var raycastHitCollider = hitObjects[i].collider;
                //If the collider exists and if a TransparentEnvrionment component also exists, then its confirmed
                if (raycastHitCollider && raycastHitCollider.TryGetComponent<TransparentEnvironment>(out var fadeableObject))
                    playerObscuringObjects.Push(fadeableObject);
            }

            //For every fadeable object/target that the raycast was able to find,
            foreach (TransparentEnvironment fadeableObject in playerObscuringObjects)
            {
                //If this fadeable object does not yet exist inside the dictionary,
                if (!fadeableEnvironmentFlags.TryGetValue(fadeableObject, out bool value))
                {
                    //Add the fadeable object and fade it out
                    fadeableObject.FadeOut();
                }
                //Whether or not the object was already in the dictionary, it was hit during this pass
                fadeableEnvironmentFlags[fadeableObject] = true;

            }

            //Then, for every existing key value pair inside the dictionary,
            foreach (var key in fadeableEnvironmentFlags.Keys.ToList())
            {
                //If the fadeable object was not raycasted over again,
                if (!fadeableEnvironmentFlags[key])
                {
                    //Fade in the object & add the object for removal
                    key.FadeIn();
                    targetsToRemove.Push(key);
                }
                //Now mark all keys as dirty (they must be raycasted over again or be faded in next loop)
                fadeableEnvironmentFlags[key] = false;
            }


            //For every object that needs to be removed
            foreach (var objs in targetsToRemove)
            {
                //Remove the object from the dictionary
                fadeableEnvironmentFlags.Remove(objs);
            }

            //Dispose of the tracked objects that obscure players and also removeable targets
            playerObscuringObjects.Clear();
            targetsToRemove.Clear();

            yield return new WaitForEndOfFrame();
        }
    }
}
