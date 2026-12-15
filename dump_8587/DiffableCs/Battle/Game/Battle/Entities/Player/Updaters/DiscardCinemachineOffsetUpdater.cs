namespace Game.Battle.Entities.Player.Updaters;

public class DiscardCinemachineOffsetUpdater : IUpdater
{
	private readonly CinemachineCameraOffset _cameraOffset; //Field offset: 0x10

	public DiscardCinemachineOffsetUpdater(CinemachineCameraOffset cameraOffset) { }

	public override void Update() { }

}

