namespace Game.Battle.Entities.Player.Spread;

public class PlayerFakeSpreadModelUpdater : IUpdater
{
	private const float _shotPulseDuration = 0,04; //Field offset: 0x0
	private const float _shotPulseStrength = 0,15; //Field offset: 0x0
	private const float _spreadDecayGraceTime = 0,05; //Field offset: 0x0
	private const float _msToSeconds = 0,001; //Field offset: 0x0
	private readonly PlayerFakeSpreadModel _fakeSpreadModel; //Field offset: 0x10
	private readonly WeaponViewDescriptions _weaponViewDescriptions; //Field offset: 0x18
	private readonly CharacterFireModel _characterFireModel; //Field offset: 0x20
	private readonly IWeaponModel _weaponModel; //Field offset: 0x28
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _controllerModel; //Field offset: 0x30
	private readonly CharacterRelativeVelocityModel _velocityModel; //Field offset: 0x38
	private WeaponDescription _previousWeapon; //Field offset: 0x40
	private float _decayStartTs; //Field offset: 0x48
	private float _baseSpread; //Field offset: 0x4C
	private float _shotPulse; //Field offset: 0x50
	private float _shotPulseStartTime; //Field offset: 0x54
	private float _velocity; //Field offset: 0x58
	private float _targetSpread; //Field offset: 0x5C

	public PlayerFakeSpreadModelUpdater(PlayerFakeSpreadModel fakeSpreadModel, WeaponViewDescriptions weaponViewDescriptions, CharacterFireModel characterFireModel, IWeaponModel weaponModel, IPrimitiveModel<CharacterControllerStateDescription> controllerModel, CharacterRelativeVelocityModel velocityModel) { }

	private void ResetSpread() { }

	private void ResolveAir() { }

	private void ResolveMove() { }

	private void ResolveSpread() { }

	public override void Update() { }

}

