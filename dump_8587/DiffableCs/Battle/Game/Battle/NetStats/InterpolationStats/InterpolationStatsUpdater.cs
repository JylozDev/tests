namespace Game.Battle.NetStats.InterpolationStats;

public class InterpolationStatsUpdater : IUpdater
{
	private readonly InterpolationStatsModel _model; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly INow _simulatedNow; //Field offset: 0x20

	public InterpolationStatsUpdater(InterpolationStatsModel model, TimeModel time) { }

	public override void Update() { }

}

