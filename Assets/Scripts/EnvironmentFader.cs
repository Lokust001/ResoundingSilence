using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnvironmentFader : MonoBehaviour
{
    private PlayerController playerTransformRef;

    [SerializeField]
    private LayerMask fadeableLayers;

    private readonly RaycastHit[] hitObjects = new RaycastHit[6];
    private readonly Dictionary<TransparentEnvironment, bool> fadeableEnvironmentFlags = new();


    private void OnEnable()
    {
        GenericPublicEvents.PlayerSpawnedIn += GetPlayerTransform;
    }

    private void GetPlayerTransform(PlayerController player)
    {
        GenericPublicEvents.PlayerSpawnedIn -= GetPlayerTransform;
        playerTransformRef = player;
        StartCoroutine(CameraRaycast());
    }

    private void OnDestroy()
    {
        GenericPublicEvents.PlayerSpawnedIn -= GetPlayerTransform;
    }

    private IEnumerator CameraRaycast()
    {
        Stack<TransparentEnvironment> activelyTrackedObjs = new();
        Stack<TransparentEnvironment> objsToRemove = new();

        while (true)
        {   
            Vector3 directionOfPlayer = playerTransformRef.transform.position - transform.position;
            //Debug.DrawLine(transform.position, directionOfPlayer.normalized * directionOfPlayer.magnitude + transform.position, Color.red);

            
            int validTargets = Physics.SphereCastNonAlloc(transform.position, 2.0f, directionOfPlayer.normalized, hitObjects, directionOfPlayer.magnitude, fadeableLayers);

            for (int i = 0; i < validTargets; i++)
            {
                var possibleTarget = hitObjects[i].collider;
                if (possibleTarget)
                    activelyTrackedObjs.Push(possibleTarget.GetComponent<TransparentEnvironment>()); 
            }

            //For every fadeable object that the raycast was able to find,
            foreach (TransparentEnvironment fadeableObject in activelyTrackedObjs)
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
                    objsToRemove.Push(key);
                }
                //Now mark all keys as dirty (they must be raycasted over again or be faded in next loop)
                fadeableEnvironmentFlags[key] = false;
            }
            

            //Remove objects or keys that were not raycasted over again
            foreach (var objs in objsToRemove)
            {
                fadeableEnvironmentFlags.Remove(objs);
            }

            activelyTrackedObjs.Clear();
            objsToRemove.Clear();

            yield return new WaitForEndOfFrame();
        }
    }
}
