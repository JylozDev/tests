namespace Game.Battle.EntityModel.CargoSeller;

public class CargoSellerViewTargetProvider : TargetProvider
{
	private readonly LocationCargoSellerDescription _locationCargoSellerDescription; //Field offset: 0x20
	private readonly CargoSellerTargetActions _targetActions; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	private readonly GlobalModel _globalModel; //Field offset: 0x40
	private readonly SectorDescription _locationSector; //Field offset: 0x48

	public CargoSellerViewTargetProvider(LocationCargoSellerDescription locationCargoSellerDescription, CargoSellerTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys, GlobalModel globalModel, SectorDescription locationSector) { }

	protected virtual ITargetAction GetTargetAction() { }

}

