namespace Game.Battle.Logs;

public class BattleLogsUpdater : IUpdater
{
	private readonly IUpdater[] _updaters; //Field offset: 0x10

	public BattleLogsUpdater(BattleModel battleModel, TargetSubsystemFilters targetSubsystems, TargetSubsystemFilters targetVehicleSubsystems) { }

	public override void Update() { }

}

