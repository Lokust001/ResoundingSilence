/* Author: Dalsten Yan
 * Contributors: Brad Dixon
 * Last Modified: 11/24/26
 * Summary: Script that simulates enemy movement, seeking, charing down, and retreating
 * TODO: Dalsten is going to add functionality for the enemy getting knocked back
 */
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyWalk : MonoBehaviour, ISharedEnemyBehaviors, ICustomEnabler, ICustomDisabler
{
    private readonly WaitForFixedUpdate cachedPhysicsStepTime = new();

    private NavMeshAgent navMeshAgent;
    private float normalSpeed;
    private PlayerController playerReference;

    private Coroutine walkingCoroutine;
    
    private BaseEnemyScriptable enemyData;

    private EnemyAttack enemyAttack;

    Transform enemyTransform;
    CapsuleCollider capsuleCollider;

    private GameObject enemyModel;
    private Rigidbody rigidbody;

    private float enemyScale;

    private Vector3 topColliderLocalPos;
    private Vector3 bottomColliderLocalPos;

    [SerializeField] LayerMask chargeStopLayers;

    private LayerMask playerLayer;

    private readonly Vector3 DEBUG_CAST_OFFSET = new(0, 0, 0.25f);

    [HideInInspector] public bool LookAtPlayer;

    /// <summary>
    /// Grabs necessary components and assigns enemyTransform to transform component
    /// </summary>
    private void InitializeVariables() 
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        enemyAttack = GetComponentInChildren<EnemyAttack>();
        capsuleCollider = GetComponent<CapsuleCollider>();

        if (GetComponent<Enemy>().EnemyModel != null)
        {
            enemyModel = GetComponent<Enemy>().EnemyModel;
        }
        rigidbody = GetComponent<Rigidbody>();
        enemyTransform = transform;
        normalSpeed = navMeshAgent.speed;

        Vector3 lossyScale = transform.lossyScale;
        enemyScale = Mathf.Max(lossyScale.x, lossyScale.y, lossyScale.z);


        float modelThickness = capsuleCollider.height / 2 - capsuleCollider.radius;
        topColliderLocalPos = capsuleCollider.center - Vector3.up * modelThickness;
        bottomColliderLocalPos = capsuleCollider.center + Vector3.up * modelThickness;

        playerLayer = LayerMask.GetMask("Player");
    }

    /// <summary>
    /// Start a coroutine for ranged enemies to strafe towards the enemies
    /// </summary>
    public void StrafeTowardsPlayer() 
    {
        StopApproachingPlayer();
        if(LookAtPlayer)
        {
            return;
        }
        walkingCoroutine = StartCoroutine(StrafeWalking());
    }

    /// <summary>
    /// Start a coroutine for melee enemies to directly follow the player
    /// </summary>
    public void FollowPlayer() 
    {
        StopApproachingPlayer();
        walkingCoroutine = StartCoroutine(FollowWalking());
    }

    /// <summary>
    /// Stop searching for the player by constraining the nav mesh agent
    /// </summary>
    public void StopApproachingPlayer() 
    {
        if (GetComponent<Enemy>().EnemyModel != null)
            GetComponent<Enemy>().EnemyAnimator.SetFloat("EnemySpeed", 0);
        navMeshAgent.isStopped = true;
        if (walkingCoroutine != null) 
        {
            StopCoroutine(walkingCoroutine);
            walkingCoroutine = null;
        }
    }

    /// <summary>
    /// Sets the navmesh agent speed to the melee range speed
    /// </summary>
    public void SetEngagingMeleeSpeed() 
    {
        navMeshAgent.speed = enemyData.meleeRangeSpeed;
    }

    /// <summary>
    /// Reverts the navmesh agent speed back to normal
    /// </summary>
    public void SetNormalSpeed() 
    {
        navMeshAgent.speed = normalSpeed;
    }

    /// <summary>
    /// Given a distance, make the enemy charge towards the direction they were facing
    /// </summary>
    /// <param name="chargeDistance"></param>
    /// <returns></returns>
    public IEnumerator ChargeTowardsLocation(float chargeDistance) 
    {
        //Double the charge distance to account for the offset of the dash indicator AND enemy scale
        float finalChargingDistance = 2 * chargeDistance * enemyScale;

        Vector3 enemyForwardChargeDistance = transform.forward * finalChargingDistance;
        
        //Move the enemy towards the destination, then wait until they get there
        Vector3 chargeDestination = transform.position + enemyForwardChargeDistance;

        //Find the distance from the enemy's current position to the destination of the charge
        //using square magnitude for more efficiency
        float destinationDistance = Vector3.Distance(enemyTransform.position, chargeDestination);

        Vector3 point1 = transform.TransformPoint(topColliderLocalPos);
        Vector3 point2 = transform.TransformPoint(bottomColliderLocalPos);

        //CapsuleCast to see if there is enough space to charge towards destination
        //(kept in variable instead of if statement for easier debugging in the future)
        bool insufficientChargingSpace = Physics.CapsuleCast(point1, point2, capsuleCollider.radius * enemyScale, transform.forward, out RaycastHit terrainHit, finalChargingDistance, chargeStopLayers, QueryTriggerInteraction.Ignore);
        //Make the rigidbody on the enemy temporarily kinematic to avoid letting it be interrupted by the player
        if (insufficientChargingSpace)
        {
            Vector3 chargeDirection = (chargeDestination - transform.position).normalized;
            Vector3 colliderOffsetDirection = 2 * capsuleCollider.radius * enemyScale * chargeDirection;
            chargeDestination = terrainHit.point - colliderOffsetDirection;
            destinationDistance = Vector3.Distance(enemyTransform.position, chargeDestination);
        }
        //else { Debug.Log("Normal Charge");  }
        

        //[Charging Start]
        rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

        //While there is still a significant gap or distance between the enemy and its charge destination,
        //calculate its current distance from its goal, move the enemy towards the goal by a factor of its chargeSpeedForce,
        //and finally wait a frame then repeat
        while (destinationDistance > enemyData.chargeDestinationAccuracy) 
        {
            //Debug.Log(destinationDistance + " Distance: ");
            destinationDistance = Vector3.Distance(enemyTransform.position, chargeDestination);
            Vector3 nextPhysicsMovePosition = Vector3.MoveTowards(enemyTransform.position, chargeDestination, enemyData.chargeSpeedForce * Time.fixedDeltaTime);

            float nextPhysicsMoveDistance = Vector3.Distance(transform.position, nextPhysicsMovePosition - DEBUG_CAST_OFFSET);

            point1 = transform.TransformPoint(topColliderLocalPos) + DEBUG_CAST_OFFSET;
            point2 = transform.TransformPoint(bottomColliderLocalPos) + DEBUG_CAST_OFFSET;


            //IF we find a player while charging mid-step, and they don't take damage, then handle that
            //For the future, we can also change behavior to move right beside player and automatically
            //trigger their collision code instead of manually triggering it
            if (Physics.CapsuleCast( point1, point2, capsuleCollider.radius, transform.forward,
                out RaycastHit playerHit, nextPhysicsMoveDistance, playerLayer, QueryTriggerInteraction.Ignore) && !playerReference.PlayerIsInvincible() )
            {

                //First and foremost so that the player doesn't take any extra collisions
                enemyAttack.DamagePlayer(playerReference);

                rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

                Vector3 impactPosition = playerHit.collider.transform.position - (2 * capsuleCollider.radius * transform.forward);
                rigidbody.MovePosition(impactPosition);
                yield return cachedPhysicsStepTime;
                continue;
            }
            rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;


            rigidbody.MovePosition(nextPhysicsMovePosition);
            yield return cachedPhysicsStepTime;
        }
        //[Charging End]

        //Stop ignoring player/phasing through at the end of the charge
        SetIgnorePlayerCollision(false);

        rigidbody.linearVelocity = rigidbody.angularVelocity = Vector3.zero;
    }

    /// <summary>
    /// Move closer towards the player one cycle at a time until the player is reached or a new strafe is started
    /// </summary>
    /// <returns></returns>
    private IEnumerator StrafeWalking() 
    {
        navMeshAgent.isStopped = false;
        navMeshAgent.destination = CalculateMovementVariability();
        if (GetComponent<Enemy>().EnemyModel != null)
            GetComponent<Enemy>().EnemyAnimator.SetFloat("EnemySpeed", 0.5f);

        while (navMeshAgent.hasPath) 
        {
            yield return new WaitForFixedUpdate();
        }
    }

    /// <summary>
    /// Follow the player completely until the player is within range
    /// </summary>
    /// <returns></returns>
    private IEnumerator FollowWalking() 
    {
        navMeshAgent.isStopped = false;
        Transform playerTransform = playerReference.transform;
        if (GetComponent<Enemy>().EnemyModel != null)
            GetComponent<Enemy>().EnemyAnimator.SetFloat("EnemySpeed", 0.5f);

        while (navMeshAgent.isActiveAndEnabled)
        {
            navMeshAgent.destination = playerTransform.position;
            yield return new WaitForFixedUpdate();
        }
    }

    /// <summary>
    /// Helper method that uses trignometry to repeatedly calculate a random position to walk towards or retreat towards until one is found
    /// </summary>
    /// <param name="offset"></param>
    /// <returns></returns>
    private Vector3 CalculateMovementVariability(int offset = 0) 
    {
        //Splits the approach or retreat ariability degrees into two so that it encompasses as much the left of the circle as the right from the front
        int halfPieSlice = offset == 0 ? enemyData.approachDestinationVariabilityDegrees / 2 : enemyData.retreatDestinationVariabilityDegrees / 2;
        //Scales the rotated player offset for a minimum retreat distance
        float playerOffsetScaler = offset == 0 ? 1 : enemyData.retreatDistance;

        //Base case for while loop
        bool validLocation = false;
        //Return value
        Vector3 finalGoal = transform.position;

        //Fail-safe
        int attempts = 0;

        
        while (!validLocation) 
        {
            //Generates a random approach angle to rotate the destination by
            int currentApproachAngleOffset = Random.Range(-halfPieSlice, halfPieSlice + 1);
            currentApproachAngleOffset += offset;

            Vector3 offsetFromPlayer = playerReference.transform.position - transform.position;
            Vector3 rotatedOffset = Quaternion.Euler(0, currentApproachAngleOffset, 0) * offsetFromPlayer * playerOffsetScaler;
            finalGoal = transform.position + rotatedOffset;

            //[Uncomment for debug]
            //Debug.Log("Location Calculation attempt #" + (attempts + 1)+ ": Rotated movement destination by " + currentApproachAngleOffset + " degrees");

            //Checks the destination to see if it is a valid navmesh location
            validLocation = NavMesh.SamplePosition(finalGoal, out _, capsuleCollider.height, LayerMask.NameToLayer("Ground"));
            attempts++;
            if (attempts >= enemyData.maxVariabilityDestinationAttempts) 
            {
                Debug.LogWarning("Warning! " + gameObject.name + " failed to calculate a valid movement location");
                finalGoal = transform.position;
                break;
            }
        }

        return finalGoal;
    }

    /// <summary>
    /// Knocks the enemy back in a given direction with a given force
    /// force is calculated with the convergent geometric series
    /// </summary>
    /// <returns></returns>
    public IEnumerator KnockbackEnemy(Vector3 knockbackDir, float knockbackForce)
    {

        //Calculates first iteration of knockback force, x/2 and sets rb to not be kinematic so that it can be affected by forces
        float scaleableKnockbackForce = knockbackForce / 2.0f;
        rigidbody.isKinematic = false;

        //Gradually changes the enemy's velocity on each physics step frames through a force addition
        while (scaleableKnockbackForce > 0.01f) 
        {
            Vector3 kbDirectedForce = knockbackDir * scaleableKnockbackForce;
            rigidbody.AddForce(kbDirectedForce, ForceMode.VelocityChange);
            scaleableKnockbackForce /= 2.0f;
            yield return new WaitForFixedUpdate();
        }

        //Re-enables rigidbody kinematic
        rigidbody.isKinematic = true;
    }

    /// <summary>
    /// Move away from the player towards a valid location
    /// </summary>
    /// <returns></returns>
    public IEnumerator RetreatWalking() 
    {
        navMeshAgent.isStopped = false;
        navMeshAgent.destination = CalculateMovementVariability(180);
        if (GetComponent<Enemy>().EnemyModel != null)
            GetComponent<Enemy>().EnemyAnimator.SetFloat("EnemySpeed", 0.5f);

        while (navMeshAgent.hasPath)
        {
            yield return new WaitForFixedUpdate();
        }
    }

    /// <summary>
    /// [Deprecated] Move away from the player by a specified distance over time 
    /// </summary>
    /// <returns></returns>
    public IEnumerator MoveAwayFromPlayer() 
    {
        Transform playerTransform = playerReference.transform;
        Vector3 directionToPlayer = (enemyTransform.position - playerTransform.position).normalized;
        directionToPlayer.y = 0;

        Vector3 retreatPosition = enemyTransform.position + (directionToPlayer * enemyData.retreatDistance);
        navMeshAgent.destination = retreatPosition;
        navMeshAgent.isStopped = false;

        float distance = Vector3.Distance(enemyTransform.position, retreatPosition);
        float accuracy = enemyData.retreatAccuracyThreshold;
        Vector3 prevPos;

        while (distance > accuracy) 
        {
            prevPos = enemyTransform.position;
            distance = Vector3.Distance(enemyTransform.position, retreatPosition);
            yield return new WaitForFixedUpdate();
            if (prevPos == enemyTransform.position) 
            {
                Debug.Log("Stuck");
                navMeshAgent.ResetPath();
                navMeshAgent.SetDestination(retreatPosition);
            }
        }

        enemyTransform.position = retreatPosition;
        navMeshAgent.isStopped = true;
        Debug.Log("Finished Retreat");
    }

    /// <summary>
    /// Adds or removes the player layer from the enemy's exclusion layers
    /// </summary>
    /// <param name="value"></param>
    public void SetIgnorePlayerCollision(bool value) 
    {
        if (value)
        {
            rigidbody.excludeLayers |= 1 << LayerMask.NameToLayer("Player");
        }
        else 
        {
            rigidbody.excludeLayers &= ~(1 << LayerMask.NameToLayer("Player"));
        }
        rigidbody.WakeUp();
    }

    /// <summary>
    /// Casts the scriptable object into a BaseEnemyScriptable and assigns the data of the enemy to this script
    /// </summary>
    /// <param name="baseScriptable"></param>
    public void ReceiveEnemyData(BaseScriptableObject baseScriptable)
    {
        enemyData = (BaseEnemyScriptable)baseScriptable;
        InitializeVariables();
    }

    /// <summary>
    /// Specifies which components on this enemy to enable when it is called to be enabled
    /// </summary>
    public void EnableEntity()
    {
        playerReference = FindAnyObjectByType<PlayerController>();
        if (enemyModel != null)
        {
            enemyModel.SetActive(true);
        }
        else
        {
            GetComponent<MeshRenderer>().enabled = true;
        }
        capsuleCollider.enabled = true;
        StartCoroutine(EnemyFacingPlayer());
    }

    /// <summary>
    /// Specifies which components & methods to discable when this enemy needs to be disabled
    /// </summary>
    public void DisableEntity()
    {
        DeAggroEnemy();
        if (enemyModel != null)
        {
            enemyModel.SetActive(false);
        }
        else
        {
            GetComponent<MeshRenderer>().enabled = false;
        }
        capsuleCollider.enabled = false;
    }

    /// <summary>
    /// De-aggro's the enemy's movement behavior by stopping all movement coroutines
    /// </summary>
    public void DeAggroEnemy() 
    {
        StopApproachingPlayer();
        SetNormalSpeed();
        StopAllCoroutines();
    }

    /// <summary>
    /// Lets the enemy know if they should look at the player.
    /// </summary>
    private IEnumerator EnemyFacingPlayer()
    {
        while (LookAtPlayer) 
        {
            transform.LookAt(playerReference.transform);
            yield return new WaitForFixedUpdate();
        }
    }
}
