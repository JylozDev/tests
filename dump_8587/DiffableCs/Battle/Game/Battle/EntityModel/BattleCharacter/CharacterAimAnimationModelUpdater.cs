namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterAimAnimationModelUpdater : IUpdater
{
	private readonly CharacterAimingModel _aimingModel; //Field offset: 0x10
	private readonly IWeaponModel _weaponModel; //Field offset: 0x18
	private readonly AimStateModel _aimTransition; //Field offset: 0x20
	private readonly AimingModel _aiming; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly HealthModel _health; //Field offset: 0x38

	public CharacterAimAnimationModelUpdater(CharacterAimingModel aimingModel, IWeaponModel weaponModel, AimStateModel aimTransition, AimingModel aiming, INow now, HealthModel health) { }

	public override void Update() { }

}

