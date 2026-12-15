namespace Game.Battle.Entities.TaxPoint;

public class TaxPointTargetProvider : TargetProvider
{
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly TaxPointTargetActions _targetActions; //Field offset: 0x30
	private readonly LocationSettlementCashDescription _settlementCashDescription; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40

	public TaxPointTargetProvider(TaxPointTargetActions targetActions, UnavailableTargetActionsKeys unavailableKeys, IBattleEntitiesModel battleEntitiesModel, LocationSettlementCashDescription settlementCashDescription, INow now) { }

	protected virtual ITargetAction GetTargetAction() { }

}

