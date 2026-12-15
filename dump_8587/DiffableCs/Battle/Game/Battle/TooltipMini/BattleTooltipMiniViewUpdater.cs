namespace Game.Battle.TooltipMini;

public class BattleTooltipMiniViewUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public BattleTooltipMiniViewUpdater(SlotTooltipMiniView tooltipView, BattleScreenContent battleScreenContent, GlobalUISoundModel uiSoundModel, TooltipMiniModel tooltipModel, IRegisterDisposable disposable, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

