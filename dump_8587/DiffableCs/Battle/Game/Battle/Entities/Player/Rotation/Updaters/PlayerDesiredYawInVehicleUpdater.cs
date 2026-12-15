namespace Game.Battle.Entities.Player.Rotation.Updaters;

public class PlayerDesiredYawInVehicleUpdater : IUpdater
{
	private readonly DesiredYawModel _clientDesiredYawModel; //Field offset: 0x10
	private readonly DesiredYawModel _serverDesiredYawModel; //Field offset: 0x18
	private readonly PlayerRotationInputModel _playerRotationInputModel; //Field offset: 0x20

	public PlayerDesiredYawInVehicleUpdater(DesiredYawModel clientDesiredYawModel, DesiredYawModel serverDesiredYawModel, PlayerRotationInputModel playerRotationInputModel) { }

	public override void Update() { }

}

