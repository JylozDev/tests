namespace Game.Battle.Inputs;

public class LeaveVehicleInputUpdater : IUpdater
{
	private const long _blockTimeAfterInVehicle = 300; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly InputModel _leaveVehicleInputModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private long _endTs; //Field offset: 0x30
	private bool _canTrigger; //Field offset: 0x38

	public LeaveVehicleInputUpdater(IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, InputModel leaveVehicleInputModel, INow now) { }

	public override void Update() { }

}

