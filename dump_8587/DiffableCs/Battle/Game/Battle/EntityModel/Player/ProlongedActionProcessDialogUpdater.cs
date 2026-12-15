namespace Game.Battle.EntityModel.Player;

public class ProlongedActionProcessDialogUpdater : IUpdater
{
	private readonly INow _now; //Field offset: 0x10
	private readonly ProlongedInteractionDialogModel _prolongedInteractionDialogModel; //Field offset: 0x18
	private readonly ProlongedActionProcessModel _prolongedActionProcessModel; //Field offset: 0x20
	private readonly PredictionExtraTimeModel _predictionExtraTimeModel; //Field offset: 0x28
	private readonly BattleCharacterModel _characterModel; //Field offset: 0x30

	public ProlongedActionProcessDialogUpdater(INow now, ProlongedInteractionDialogModel prolongedInteractionDialogModel, ProlongedActionProcessModel prolongedActionProcessModel, PredictionExtraTimeModel predictionExtraTimeModel, BattleCharacterModel characterModel) { }

	private bool IsActionVisible() { }

	public override void Update() { }

}

