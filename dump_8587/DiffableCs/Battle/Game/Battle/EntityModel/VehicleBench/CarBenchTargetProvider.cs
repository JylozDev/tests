namespace Game.Battle.EntityModel.VehicleBench;

public class CarBenchTargetProvider : TargetActionsProvider
{
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x20
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x28
	private readonly CarBenchTargetActions _targetActions; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly BattleModel _battleModel; //Field offset: 0x40
	private readonly int _entityId; //Field offset: 0x48
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x50
	private readonly List<IPlotCarModel> _carSlots; //Field offset: 0x58
	private readonly float _summonVisibleDistanceSqr; //Field offset: 0x60

	public CarBenchTargetProvider(BattleModel battleModel, CarBenchTargetActions targetActions, int entityId, LocalizationKeys localizationKeys, List<IPlotCarModel> carSlots, float summonVisibleDistanceSqr) { }

	private bool CanSummonAny(long publicId) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

	private bool HasAnyVehicle() { }

}

