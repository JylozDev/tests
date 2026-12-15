namespace Game.Battle.CargoExchanger;

public class CargoExchangerRewardViewUpdater : IUpdater
{
	private readonly CargoExchangerDialogModel _dialogModel; //Field offset: 0x10
	private readonly CargoExchangerDialogView _dialogView; //Field offset: 0x18
	private readonly BattleCharacterModel _playerServerModel; //Field offset: 0x20
	private readonly LocationDescription _locationDescription; //Field offset: 0x28
	private int _totalRevenue; //Field offset: 0x30

	public CargoExchangerRewardViewUpdater(CargoExchangerDialogModel dialogModel, CargoExchangerDialogView dialogView, BattleCharacterModel playerServerModel, LocationDescription locationDescription) { }

	private int GetCargoesRawCost() { }

	public override void Update() { }

}

