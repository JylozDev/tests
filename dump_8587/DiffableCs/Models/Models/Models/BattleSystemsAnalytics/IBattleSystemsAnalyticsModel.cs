namespace Models.Models.BattleSystemsAnalytics;

public interface IBattleSystemsAnalyticsModel
{

	public void SendAffectedByDamageZoneEffect(int entityId, DamageZoneEffectDescription effect, ITransformModel transformModel) { }

	public void SendEmote(int entityId, string emoteId) { }

	public void SendItemUsed(int entityId, InventoryItemDescription item, bool isFromPocket, ITransformModel transformModel) { }

}

