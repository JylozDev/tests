namespace Game.Battle.Entities.Player.Vehicle.Updaters;

public class CharacterConstrictByRoof : IUpdater
{
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x10
	private readonly CharacterCustomizationModel _customizationModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly IReadOnlyDictionary<Int32, CarEntityView> _carViews; //Field offset: 0x28

	public CharacterConstrictByRoof(InVehicleModel inVehicleModel, CharacterCustomizationModel customizationModel, IBattleEntitiesModel battleEntitiesModel, IReadOnlyDictionary<Int32, CarEntityView> carViews) { }

	private ValueTuple<Vector3, Vector3> GetActualPositionAndNormal() { }

	public override void Update() { }

}

