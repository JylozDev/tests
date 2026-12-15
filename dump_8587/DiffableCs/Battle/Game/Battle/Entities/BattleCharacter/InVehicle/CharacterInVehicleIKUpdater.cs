namespace Game.Battle.Entities.BattleCharacter.InVehicle;

public class CharacterInVehicleIKUpdater : IUpdater
{
	private readonly CharacterWithWeaponAnimationView _characterAnimationView; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x18
	private readonly InVehicleModel _inVehicle; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly IReadOnlyDictionary<Int32, CarEntityView> _carViews; //Field offset: 0x30
	private readonly IReadOnlyDictionary<Int32, HelicopterEntityView> _helicViews; //Field offset: 0x38
	private bool _isIKSetup; //Field offset: 0x40

	public CharacterInVehicleIKUpdater(CharacterWithWeaponAnimationView characterAnimationView, IBattleCharacterStateModel stateModel, InVehicleModel inVehicle, IBattleEntitiesModel battleEntitiesModel, IReadOnlyDictionary<Int32, CarEntityView> carViews, IReadOnlyDictionary<Int32, HelicopterEntityView> helicViews) { }

	private void SetupIK(VehicleAnimationView vehicleAnimationView, VehicleSeatsModel seatsModel) { }

	private void SetupInCarIK() { }

	private void SetupInHelicopterIK() { }

	public override void Update() { }

}

