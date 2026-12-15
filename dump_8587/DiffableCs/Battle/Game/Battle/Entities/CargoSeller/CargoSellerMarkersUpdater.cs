namespace Game.Battle.Entities.CargoSeller;

public class CargoSellerMarkersUpdater : IUpdater
{
	private readonly Marker3DIconModel _marker3DModel; //Field offset: 0x10
	private readonly CargoSellerView _cargoSellerView; //Field offset: 0x18

	public CargoSellerMarkersUpdater(BattleModel battleModel, LocationCargoSellerDescription locationCargoSellerDescription, CargoSellerView cargoSellerView, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

