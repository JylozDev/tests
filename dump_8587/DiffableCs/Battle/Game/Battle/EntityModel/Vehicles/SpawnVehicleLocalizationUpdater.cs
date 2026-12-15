namespace Game.Battle.EntityModel.Vehicles;

public class SpawnVehicleLocalizationUpdater : IUpdater
{
	private readonly PlayerBattleModel _playerBattleModel; //Field offset: 0x10
	private readonly IPrimitiveModel<PlayerRoleDescription> _role; //Field offset: 0x18
	private readonly HintTipKeys _hintTipKeys; //Field offset: 0x20
	private readonly CarSkinViewDescriptions _carSkinViewDescriptions; //Field offset: 0x28
	private readonly HelicopterSkinViewDescriptions _helicopterSkinViewDescriptions; //Field offset: 0x30
	private LocalizedString _selectedCarName; //Field offset: 0x38
	private LocalizedString _selectedHelicopterName; //Field offset: 0x40

	public SpawnVehicleLocalizationUpdater(PlayerBattleModel playerBattleModel, IPrimitiveModel<PlayerRoleDescription> role, HintTipKeys hintTipKeys, CarSkinViewDescriptions carSkinViewDescriptions, HelicopterSkinViewDescriptions helicopterSkinViewDescriptions) { }

	private CarDescription GetSelectedCar() { }

	private HelicopterDescription GetSelectedHelicopter() { }

	public override void Update() { }

	private void UpdateCarHint() { }

	private void UpdateHelicopterHint() { }

}

