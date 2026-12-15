namespace Game.Battle.EntityModel.Plot;

public class LaptopTargetProvider : TargetProvider
{
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x20
	private readonly NPCDescription _description; //Field offset: 0x28
	private readonly IPlotInteractiveActions _targetActions; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly int _entityId; //Field offset: 0x40
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x48
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x50
	private readonly INow _now; //Field offset: 0x58
	private readonly bool _isPartyAvailable; //Field offset: 0x60

	public LaptopTargetProvider(BattleModel battleModel, LocationNpcDescription description, IPlotInteractiveActions targetActions, LocalizationKeys localizationKeys, bool isPartyAvailable = false) { }

	protected virtual ITargetAction GetTargetAction() { }

}

