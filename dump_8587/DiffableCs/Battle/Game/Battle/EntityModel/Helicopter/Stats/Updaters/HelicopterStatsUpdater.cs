namespace Game.Battle.EntityModel.Helicopter.Stats.Updaters;

public class HelicopterStatsUpdater : IUpdater
{
	private readonly HelicopterStatsDebugView _view; //Field offset: 0x10
	private readonly HelicopterStatsDebugModel _model; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private bool _isInsideHelicopter; //Field offset: 0x28

	public HelicopterStatsUpdater(HelicopterStatsDebugView view, HelicopterStatsDebugModel model, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

