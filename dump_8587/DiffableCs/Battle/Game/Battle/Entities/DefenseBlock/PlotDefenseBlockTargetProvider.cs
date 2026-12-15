namespace Game.Battle.Entities.DefenseBlock;

public class PlotDefenseBlockTargetProvider : TargetProvider
{
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x20
	private readonly DefenseBlockPublicModel _publicDefenseBlock; //Field offset: 0x28
	private readonly PlotDefenseBlockTargetActions _targetActions; //Field offset: 0x30
	private readonly BattleModel _battleModel; //Field offset: 0x38
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly int _privateDefenseBlockId; //Field offset: 0x48
	private readonly int _publicDefenseBlockId; //Field offset: 0x4C
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x50
	private readonly INow _now; //Field offset: 0x58
	private readonly LocalizedString _requireItemNotification; //Field offset: 0x60

	public PlotDefenseBlockTargetProvider(DefenseBlockPublicModel publicDefenseBlock, PlotDefenseBlockTargetActions targetActions, BattleModel battleModel, int privateDefenseBlockId, int publicDefenseBlockId, LocalizationKeys localizationKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

