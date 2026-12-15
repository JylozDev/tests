namespace Game.Battle.Entities.Vehicles.Updaters;

public class VehicleConstraintIslandEnableUpdater : LODUpdater, IUpdater
{
	private const int _ticksCountBeforeDisable = 1; //Field offset: 0x0
	private readonly ConstraintSolverData _constraintSolverData; //Field offset: 0x18
	private readonly ConstraintIslandModel _constraintIslandModel; //Field offset: 0x20
	private readonly Func<Boolean> _isSleepingFunc; //Field offset: 0x28
	private int _disableCounter; //Field offset: 0x30

	public VehicleConstraintIslandEnableUpdater(ConstraintSolverData constraintSolverData, ConstraintIslandModel constraintIslandModel, Func<Boolean> isSleepingFunc) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

