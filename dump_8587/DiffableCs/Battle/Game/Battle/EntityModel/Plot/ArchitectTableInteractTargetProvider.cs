namespace Game.Battle.EntityModel.Plot;

public class ArchitectTableInteractTargetProvider : TargetActionsProvider
{
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x20
	private readonly IPlotInteractiveActions _targetActions; //Field offset: 0x28
	private readonly TargetAction _evictAction; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly int _plotId; //Field offset: 0x40
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x48
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x50
	private readonly InventoryItemDescription _evictPriceItem; //Field offset: 0x58

	public ArchitectTableInteractTargetProvider(ISettlementHelperModel settlementHelperModel, IPlotInteractiveActions targetActions, TargetAction evictAction, IBattleEntitiesModel battleEntitiesModel, int plotId, LocalizationKeys localizationKeys, IPartyMemberAccessModel partyMemberAccessModel) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

	private PlotModel TryGetPlotModel() { }

	private void ValidateEvictAction(List<ITargetAction> actions, BattleCharacterModel playerServerModel, int playerid) { }

	private void ValidateUseAction(BattleCharacterModel playerServerModel, List<ITargetAction> actions) { }

}

