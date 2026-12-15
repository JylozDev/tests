namespace Game.Battle.Entities.Car;

public class CarUpgradesHolderTargetProvider : TargetProvider
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly CarModel _carServerModel; //Field offset: 0x28
	private readonly ICarUpgradesHolderTargetActions _targetActions; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	private readonly bool _isPlotCar; //Field offset: 0x40

	public CarUpgradesHolderTargetProvider(ICarUpgradesHolderTargetActions targetActions, UnavailableTargetActionsKeys unavailableKeys, IBattleEntitiesModel battleEntitiesModel, CarModel carServerModel) { }

	protected virtual ITargetAction GetTargetAction() { }

}

