namespace Game.Battle.EntityModel.VehicleBench;

public class HelicopterBenchTargetProvider : TargetActionsProvider
{
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x20
	private readonly HelicopterBenchTargetActions _targetActions; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly BattleModel _battleModel; //Field offset: 0x38
	private readonly int _entityId; //Field offset: 0x40
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x48
	private readonly IReadOnlyList<PlotHelicopterModel> _helicopterSlots; //Field offset: 0x50
	private readonly float _summonVisibleDistanceSqr; //Field offset: 0x58

	public HelicopterBenchTargetProvider(BattleModel battleModel, HelicopterBenchTargetActions targetActions, int entityId, LocalizationKeys localizationKeys, IReadOnlyList<PlotHelicopterModel> helicopterSlots, float summonVisibleDistanceSqr) { }

	private bool CanSummonAny(long publicId) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

	private bool HasAnyVehicle() { }

}

