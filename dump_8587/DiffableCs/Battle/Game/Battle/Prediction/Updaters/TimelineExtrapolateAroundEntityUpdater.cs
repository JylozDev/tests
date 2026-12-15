namespace Game.Battle.Prediction.Updaters;

public class TimelineExtrapolateAroundEntityUpdater : IUpdater
{
	private readonly TimelineEntitiesModel _entities; //Field offset: 0x10
	private readonly TimelineExtrapolateAroundEntityModel _extrapolateAroundEntity; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20

	public TimelineExtrapolateAroundEntityUpdater(TimelineEntitiesModel entities, TimelineExtrapolateAroundEntityModel extrapolateAroundEntity, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

