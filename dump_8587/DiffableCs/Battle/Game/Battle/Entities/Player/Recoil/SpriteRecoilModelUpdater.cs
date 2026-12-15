namespace Game.Battle.Entities.Player.Recoil;

public class SpriteRecoilModelUpdater : IUpdater
{
	private const float DefaultDecaySpeed = 5; //Field offset: 0x0
	private readonly IWeaponModel _weapon; //Field offset: 0x10
	private readonly CharacterFireModel _fireModel; //Field offset: 0x18
	private readonly WeaponViewDescriptions _weapons; //Field offset: 0x20
	private readonly PlayerRotationInputModel _rotationInput; //Field offset: 0x28
	private readonly RecoilModel _recoilModel; //Field offset: 0x30
	private Vector2 _targetRecoil; //Field offset: 0x38
	private Vector2 _random; //Field offset: 0x40
	private Vector2 _currentRecoil; //Field offset: 0x48
	private Vector2 _attackStartRecoil; //Field offset: 0x50
	private float _decayTs; //Field offset: 0x58
	private float _attackStartTime; //Field offset: 0x5C
	private float _attackDuration; //Field offset: 0x60
	private bool _isAttacking; //Field offset: 0x64
	private int _indexShot; //Field offset: 0x68

	public SpriteRecoilModelUpdater(IWeaponModel weapon, CharacterFireModel fireModel, WeaponViewDescriptions weapons, PlayerRotationInputModel rotationInput, RecoilModel recoilModel) { }

	private void CompensateRecoilAxis(float inputDelta, ref float targetRecoil, ref float currentRecoil, ref float attackStartRecoil, ref float previousRecoil) { }

	private Vector2 GetNextRecoil(Vector2 targetRecoil) { }

	private SpriteRecoilViewDescription GetRecoil(WeaponDescription weapon) { }

	private void RecoilCompensation(ref Vector2 previousRecoil) { }

	private void RecoilDecay() { }

	private void RecoilInflation() { }

	private void RecoilOverextension() { }

	public override void Update() { }

}

