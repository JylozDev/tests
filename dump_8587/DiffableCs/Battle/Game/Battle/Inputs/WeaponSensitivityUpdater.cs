namespace Game.Battle.Inputs;

public class WeaponSensitivityUpdater : IUpdater
{
	private readonly CharacterAimingModel _aimingModel; //Field offset: 0x10
	private readonly IWeaponModel _weapon; //Field offset: 0x18
	private readonly SensitivityModel _sensitivityModel; //Field offset: 0x20

	public WeaponSensitivityUpdater(CharacterAimingModel aimingModel, IWeaponModel weapon, SensitivityModel sensitivityModel) { }

	public override void Update() { }

}

