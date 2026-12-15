namespace Game.Battle.Prediction.Updaters;

public class TimelineEntitiesTimeOffsetUpdater : IUpdater
{
	private readonly TimelineEntitiesModel _entities; //Field offset: 0x10
	private readonly TimelineExtrapolateAroundEntityModel _extrapolateAroundEntity; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private long _lastPlayerTs; //Field offset: 0x30

	public TimelineEntitiesTimeOffsetUpdater(TimelineEntitiesModel entities, TimelineExtrapolateAroundEntityModel extrapolateAroundEntity, TimeModel time, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

