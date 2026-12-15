namespace Game.Battle.Party;

public class BattlePartyPanelsParentVisibleUpdater : IUpdater
{
	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly MapDialogModel _mapDialogModel; //Field offset: 0x28
	private readonly GameObject[] _views; //Field offset: 0x30
	private readonly bool _disableOnMap; //Field offset: 0x38
	private readonly RectTransform _hudContainer; //Field offset: 0x40
	private readonly RectTransform _topHudContainer; //Field offset: 0x48
	private readonly ScreenOpenChecker _screensToTopChecker; //Field offset: 0x50
	private readonly ScreenOpenChecker _screensToHideChecker; //Field offset: 0x58
	private bool _isOnTop; //Field offset: 0x60
	private bool _isVisible; //Field offset: 0x61

	public BattlePartyPanelsParentVisibleUpdater(PartyModel partyModel, BattleModel battleModel, GlobalModel globalModel, UiContainersView uiContainersView, bool disableOnMap, GameObject[] views) { }

	private bool IsVisible() { }

	private bool NeedOnTop() { }

	public override void Update() { }

}

