namespace Game.Battle.EntityModel.Player.Rotation;

public class PlayerRotationInterpolationUpdater : IUpdater
{
	private readonly IRotationModel _snapshotModel; //Field offset: 0x10
	private readonly CharacterRotationModel _resultModel; //Field offset: 0x18
	private readonly RotationTimeline _timeline; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28

	public PlayerRotationInterpolationUpdater(IRotationModel snapshotModel, CharacterRotationModel resultModel, RotationTimeline timeline, TimeModel time) { }

	private void GetOrientationSnapshot(IRotationModel rotationModel, out Quaternion snapshot) { }

	public override void Update() { }

}

