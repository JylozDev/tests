namespace Game.Battle.TooltipMini;

public class BattleTooltipMiniContextItemViewUpdater : IUpdater
{
	private readonly SlotTooltipMiniView _tooltipView; //Field offset: 0x10
	private readonly TooltipMiniModel _tooltipModel; //Field offset: 0x18
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x20
	private TooltipMiniContext _context; //Field offset: 0x28
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x30

	public BattleTooltipMiniContextItemViewUpdater(SlotTooltipMiniView tooltipView, BattleScreenContent battleScreenContent, TooltipMiniModel tooltipModel, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

