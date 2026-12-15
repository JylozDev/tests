namespace Game.Battle.Entities.Player.Camera;

public class BattleCameraModelUpdater : IUpdater
{
	private readonly BattleCameraModel _model; //Field offset: 0x10
	private readonly Transform _camera; //Field offset: 0x18
	private readonly Cinemachine3rdPersonFollow _characterFollowCamera; //Field offset: 0x20

	public BattleCameraModelUpdater(BattleCameraModel model, Transform camera, Cinemachine3rdPersonFollow characterFollowCamera) { }

	public override void Update() { }

}

