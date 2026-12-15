namespace Models.Models.WorldInterruptModel;

public interface IWorldInterruptModel
{

	public void StopArrest(int entityId, ProlongedInteractionModel prolongedInteractionModel) { }

	public void StopCloseSafe(int entityId, ProlongedInteractionModel closePanelInteractionModel) { }

	public void StopInterruptArresting(int entityId, ProlongedInteractionModel prolongedInteractionModel) { }

	public void StopRefillEquip(int characterId, ProlongedInteractionModel prolongedInteractionModel) { }

	public void StopRevivalCharacter(int entityId, ProlongedInteractionModel prolongedInteractionModel, long now) { }

}

