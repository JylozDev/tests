namespace Game.Battle.EntityModel.Player;

public class PlayerDepthOfFieldUpdater : IUpdater
{
	private const float _apertureInProcess = 5,5; //Field offset: 0x0
	private const float _apertureNotInProcess = 5,5; //Field offset: 0x0
	private readonly DepthOfField _depthOfField; //Field offset: 0x10
	private readonly CharacterAimingModel _characterAimingModel; //Field offset: 0x18
	private readonly IWeaponModel _weapon; //Field offset: 0x20
	private readonly WeaponViewDescriptions _weaponViewDescriptions; //Field offset: 0x28
	private readonly AimingModel _aimingModel; //Field offset: 0x30
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0x38
	private bool _isInProcess; //Field offset: 0x40

	public PlayerDepthOfFieldUpdater(DepthOfField depthOfField, CharacterAimingModel characterAimingModel, IWeaponModel weapon, WeaponViewDescriptions weaponViewDescriptions, AimingModel aimingModel, IPrimitiveModel<AimModeDescription> aimModeModel) { }

	public override void Update() { }

	private void UpdateAperture() { }

}

