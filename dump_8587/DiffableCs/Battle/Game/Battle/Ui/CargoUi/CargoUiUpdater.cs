namespace Game.Battle.Ui.CargoUi;

public class CargoUiUpdater : IUpdater
{
	private const int _noCargoValue = 0; //Field offset: 0x0
	private const int _hasCargoValue = 1; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly CargoUiView _cargoUiView; //Field offset: 0x18
	private bool _hasCargo; //Field offset: 0x20

	public CargoUiUpdater(IBattleEntitiesModel battleEntitiesModel, CargoUiView cargoUiView) { }

	public override void Update() { }

}

