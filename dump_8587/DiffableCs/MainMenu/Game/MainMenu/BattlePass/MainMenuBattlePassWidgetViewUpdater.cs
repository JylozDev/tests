namespace Game.MainMenu.BattlePass;

public class MainMenuBattlePassWidgetViewUpdater : IUpdater
{
	private readonly BattlePassPointsModel _pointsModel; //Field offset: 0x10
	private readonly BattlePassContentLoadingModel _contentLoadingModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly MainMenuBattlePassWidgetView _view; //Field offset: 0x28
	private readonly BattlePassSeasonHeaderViewUpdater _seasonHeaderUpdater; //Field offset: 0x30
	private readonly BattlePassRewardIndicatorUpdater _rewardIndicatorUpdater; //Field offset: 0x38
	private Nullable<Boolean> _wasActive; //Field offset: 0x40

	public MainMenuBattlePassWidgetViewUpdater(GlobalModel globalModel, BattlePassViewDescriptions viewDescriptions, MainMenuBattlePassWidgetView view) { }

	private int GetPoints() { }

	public override void Update() { }

}

