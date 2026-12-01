/* Author: Dalsten Yan
* Last Modified: 11/30/2026
* Summary: Consumable that gives player XP
* TODO: More as needed
*/

public class ExpConsumable : ConsumableBehavior
{
    public override void Consume(PlayerController player = null)
    {
        PlayerManager.Instance.GainXP((int)consumableValue);
    }
}
