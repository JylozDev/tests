namespace Game.Battle.Prediction.Updaters;

public class TimelineEntitiesTimeOffsetTargetUpdater : IUpdater
{
	private readonly TimelineEntitiesModel _entities; //Field offset: 0x10
	private readonly TimelineExtrapolateAroundEntityModel _extrapolateAroundEntity; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20

	public TimelineEntitiesTimeOffsetTargetUpdater(TimelineEntitiesModel entities, TimelineExtrapolateAroundEntityModel extrapolateAroundEntity, TimeModel time) { }

	private void CalculateTargetTimeOffsetsWhenPlayerExtrapolateAround() { }

	private void CalculateTargetTimeOffsetsWhenPlayerNotExtrapolateAround() { }

	public override void Update() { }

}

