namespace Game.Targets;

public class TargetUpdater : IUpdater
{
	private readonly TargetSubsystemFilters _filters; //Field offset: 0x10
	private readonly TargetModel _targetModel; //Field offset: 0x18
	private bool _wasEnabled; //Field offset: 0x20

	public TargetUpdater(TargetModel targetModel, TargetSubsystemFilters filters) { }

	public override void Update() { }

}

