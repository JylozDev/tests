namespace Game.Battle;

public class BattleCloseScreenOnExternalInfluencesUpdater : IUpdater
{
	private readonly ScreenModel _model; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly TimeModel _timeModel; //Field offset: 0x20

	public BattleCloseScreenOnExternalInfluencesUpdater(ScreenModel model, IBattleEntitiesModel battleEntitiesModel, TimeModel timeModel) { }

	public override void Update() { }

}

