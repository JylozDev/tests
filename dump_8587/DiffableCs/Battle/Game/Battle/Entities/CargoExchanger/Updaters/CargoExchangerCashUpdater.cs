namespace Game.Battle.Entities.CargoExchanger.Updaters;

public class CargoExchangerCashUpdater : IUpdater
{
	private readonly CargoExchangerModel _cargoExchangerModel; //Field offset: 0x10
	private readonly CargoExchangerView _cargoExchangerView; //Field offset: 0x18
	private int _cargoCashAmount; //Field offset: 0x20

	public CargoExchangerCashUpdater(CargoExchangerModel cargoExchangerModel, CargoExchangerView cargoExchangerView) { }

	public override void Update() { }

}

