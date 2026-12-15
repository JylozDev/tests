namespace Game.Battle.EntityModel.Player.Rotation;

public class ThirdPersonPlayerRotationUpdater : IUpdater
{
	private readonly Transform _rotationTransform; //Field offset: 0x10
	private readonly PlayerRotationInputModel _rotationInputModel; //Field offset: 0x18

	public ThirdPersonPlayerRotationUpdater(Transform rotationTransform, PlayerRotationInputModel rotationInputModel) { }

	public override void Update() { }

}

