/******************************************************************************
 * Author: Brad Dixon
 * Contributors:
 * Last Modified: 12/04/2026
 * Brief: Executes status effect code for as long as they persist.
 * TODO: Add status effect functinality as needed.
 * ***************************************************************************/
using UnityEngine;
using System.Collections;

public class StatusBehaviour : MonoBehaviour
{
    protected bool decayApplied = false;
    protected DecayData decayRef;
    int decayTotalDamage = 0;
    int decayDamage;
    int maxDecayDamage;
    float decayTimeElapsed = 0;
    MarkedData markedRef;
    bool isMarked = false;
    float markedTimeElasped = 0;

    /// <summary>
    /// Causes the entity to start taking decay damage
    /// </summary>
    public void InflictDecay(DecayData dRef)
    {
        decayTimeElapsed = 0;
        decayRef = dRef;
        maxDecayDamage = decayRef.DecayDamagePerStack * decayRef.MaxDecayStacks;
        decayTotalDamage = decayTotalDamage + decayRef.DecayDamagePerStack <= maxDecayDamage ? decayTotalDamage + decayRef.DecayDamagePerStack : maxDecayDamage;

        decayDamage = Mathf.CeilToInt(decayTotalDamage / decayRef.DecayTicks);

        if (!decayApplied)
        {
            decayApplied = true;
            StartCoroutine(DecayDamage());
        }
    }

    /// <summary>
    /// Deals x decay damage every y seconds
    /// </summary>
    /// <returns></returns>
    protected IEnumerator DecayDamage()
    {
        float delay = decayRef.DecayDuration / decayRef.DecayTicks;

        do
        {
            if(GetComponent<Enemy>())
            {
                GetComponent<Enemy>().EnemyTakeDamage(decayDamage);
            }
            else if(GetComponent<PlayerController>())
            {
                GetComponent<PlayerController>().TakeDamage(decayDamage);
            }

            yield return new WaitForSeconds(delay);
            decayTimeElapsed += delay;
        } while (decayTimeElapsed < decayRef.DecayDuration);

        decayApplied = false;
    }

    /// <summary>
    /// Marks an
    /// </summary>
    /// <param name="mRef"></param>
    public void MarkTarget(MarkedData mRef)
    {
        markedTimeElasped = 0;
        markedRef = mRef;

        if (isMarked)
        {
            return;
        }

        isMarked = true;
        StartCoroutine(TimeMarked());
    }

    /// <summary>
    /// Keeps track of when the enemy's marked status should run out
    /// </summary>
    /// <returns></returns>
    protected IEnumerator TimeMarked()
    {
        while (markedTimeElasped < markedRef.MarkDuration)
        {
            yield return new WaitForFixedUpdate();
            markedTimeElasped += Time.fixedDeltaTime;
        }

        isMarked = false;

        GenericPublicEvents.RemoveMarkedTarget?.Invoke(this.gameObject);
    }

    /// <summary>
    /// If you mark an enemy while already capped at marks, and you can't reset the mark, remove mark from an already marked enemy
    /// </summary>
    public void EndMarkEarly()
    {
        markedTimeElasped = markedRef.MarkDuration;
        isMarked = false;
    }

    /// <summary>
    /// When an enemy dies, give the player a buff
    /// </summary>
    protected void OnDestroy()
    {
        if(!isMarked)
        {
            return;
        }

        GenericPublicEvents.RemoveMarkedTarget?.Invoke(this.gameObject);

        int randomBuffIndex = Random.Range(0, markedRef.ListOfBuffs.Count);
        BuffData chosenBuff = markedRef.ListOfBuffs[randomBuffIndex];

        PlayerManager.Instance.GiveBuff(chosenBuff);
    }
}
