namespace Game.Battle.EntityModel.Player.Weapon;

public class OpticsShootRecoilAnimationUpdater : IUpdater
{
	private readonly CharacterFireModel _fireModel; //Field offset: 0x10
	private readonly RecoilAnimationData _recoilAnimationData; //Field offset: 0x18
	private readonly Transform _transform; //Field offset: 0x20
	private readonly PlayerRotationInputModel _rotationInputModel; //Field offset: 0x28
	private float _weight; //Field offset: 0x30

	public OpticsShootRecoilAnimationUpdater(CharacterFireModel fireModel, RecoilAnimationData recoilAnimationData, Transform transform, PlayerRotationInputModel rotationInputModel) { }

	public override void Update() { }

}

