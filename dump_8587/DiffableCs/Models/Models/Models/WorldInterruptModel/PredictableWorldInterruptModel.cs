namespace Models.Models.WorldInterruptModel;

public class PredictableWorldInterruptModel : IWorldInterruptModel
{

	public PredictableWorldInterruptModel() { }

	public override void StopArrest(int entityId, ProlongedInteractionModel prolongedInteractionModel) { }

	public override void StopCloseSafe(int entityId, ProlongedInteractionModel closePanelInteractionModel) { }

	public override void StopInterruptArresting(int entityId, ProlongedInteractionModel prolongedInteractionModel) { }

	public override void StopRefillEquip(int characterId, ProlongedInteractionModel prolongedInteractionModel) { }

	public override void StopRevivalCharacter(int entityId, ProlongedInteractionModel prolongedInteractionModel, long now) { }

}

