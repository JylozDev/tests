namespace Models.Models.WorldInterruptModel;

public class WorldInterruptModel : IWorldInterruptModel
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10

	public WorldInterruptModel(WorldEntitiesModel worldEntitiesModel) { }

	public override void StopArrest(int entityId, ProlongedInteractionModel prolongedInteractionModel) { }

	public override void StopCloseSafe(int entityId, ProlongedInteractionModel closePanelInteractionModel) { }

	public override void StopInterruptArresting(int entityId, ProlongedInteractionModel prolongedInteractionModel) { }

	public override void StopRefillEquip(int characterId, ProlongedInteractionModel prolongedInteractionModel) { }

	public override void StopRevivalCharacter(int entityId, ProlongedInteractionModel prolongedInteractionModel, long now) { }

	private bool TryGetCharacter(int entityId, out BattleCharacterModel battleCharacterModel) { }

}

