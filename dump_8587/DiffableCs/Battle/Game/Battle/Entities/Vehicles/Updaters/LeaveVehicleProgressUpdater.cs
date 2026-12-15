namespace Game.Battle.Entities.Vehicles.Updaters;

public class LeaveVehicleProgressUpdater : IUpdater
{
	private readonly GlobalInputHoldModel _inputHoldModel; //Field offset: 0x10
	private readonly TargetModel _inVehicleTargetModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly PredictionExtraTimeModel _predictionExtraTimeModel; //Field offset: 0x30
	private readonly float _minProgressByDefault; //Field offset: 0x38
	private readonly float _minProgressInConflictWithTargetSystem; //Field offset: 0x3C
	private float _progress; //Field offset: 0x40

	public LeaveVehicleProgressUpdater(GlobalInputHoldModel inputHoldModel, TargetModel inVehicleTargetModel, IBattleEntitiesModel battleEntitiesModel, INow now, PredictionExtraTimeModel predictionExtraTimeModel) { }

	public override void Update() { }

}

