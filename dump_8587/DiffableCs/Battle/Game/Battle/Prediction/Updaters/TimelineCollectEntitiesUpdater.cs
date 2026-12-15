namespace Game.Battle.Prediction.Updaters;

public class TimelineCollectEntitiesUpdater : IUpdater
{
	private readonly TimelineEntitiesModel _entities; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x20

	public TimelineCollectEntitiesUpdater(TimelineEntitiesModel entities, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

