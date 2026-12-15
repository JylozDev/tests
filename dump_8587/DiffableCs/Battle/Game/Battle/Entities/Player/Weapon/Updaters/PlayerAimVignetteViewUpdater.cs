namespace Game.Battle.Entities.Player.Weapon.Updaters;

public class PlayerAimVignetteViewUpdater : IUpdater
{
	private const float _aimingVignetteIntensityValue = 0,4; //Field offset: 0x0
	private const float _aimingVignetteSmoothnessValue = 0,5; //Field offset: 0x0
	private const float _aimingVignetteStep = 1,15; //Field offset: 0x0
	private readonly AimStateModel _aimStateModel; //Field offset: 0x10
	private readonly AimingModel _aiming; //Field offset: 0x18
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0x20
	private readonly IWeaponModel _weapon; //Field offset: 0x28
	private readonly Vignette _vignette; //Field offset: 0x30
	private readonly float _vignetteBaseIntensityValue; //Field offset: 0x38
	private readonly float _vignetteBaseSmoothnessValue; //Field offset: 0x3C

	public PlayerAimVignetteViewUpdater(BattleCharacterModel playerServerModel, Vignette vignette) { }

	public override void Update() { }

}

