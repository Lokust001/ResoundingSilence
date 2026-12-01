/* Author: Dalsten Yan
* Last Modified: 11/30/2026
 * Summary: Consumable that heals the player
 * Contributors:
 */
public class HealthConsumable : ConsumableBehavior
{
    /// <summary>
    /// Heals the player with the specified consumableValue when they touch the consumable
    /// </summary>
    /// <param name="player"></param>
    public override void Consume(PlayerController player)
    {
        PlayerManager.Instance.ChangePlayerHealth((int)consumableValue);
    }
}
