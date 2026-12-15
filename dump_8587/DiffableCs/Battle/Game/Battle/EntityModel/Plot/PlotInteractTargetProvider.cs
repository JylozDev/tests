namespace Game.Battle.EntityModel.Plot;

public class PlotInteractTargetProvider : TargetActionsProvider
{
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x20
	private readonly IPlotInteractiveActions _targetActions; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly int _entityId; //Field offset: 0x38
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x40
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x48
	private readonly bool _isPartyAvailable; //Field offset: 0x50

	public PlotInteractTargetProvider(ISettlementHelperModel settlementHelperModel, IPlotInteractiveActions targetActions, IBattleEntitiesModel battleEntitiesModel, int entityId, LocalizationKeys localizationKeys, IPartyMemberAccessModel partyMemberAccessModel, bool isPartyAvailable = false) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

