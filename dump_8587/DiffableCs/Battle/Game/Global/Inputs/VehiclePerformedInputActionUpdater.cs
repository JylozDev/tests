namespace Game.Global.Inputs;

public class VehiclePerformedInputActionUpdater : IUpdater
{
	private readonly InputModel _inputModel; //Field offset: 0x10
	private readonly InputAction _inputAction; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private bool _wasPressedOutOfVehicle; //Field offset: 0x28

	public VehiclePerformedInputActionUpdater(InputModel inputModel, InputAction inputAction, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

