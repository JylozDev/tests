namespace Game.Battle.EntityModel.Roulette.Notifications;

public class RouletteNotificationsUpdater : IUpdater
{
	private readonly RouletteEntityModel _entityModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x28
	private readonly BattleUISoundModel _uiSoundModel; //Field offset: 0x30
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x38
	private readonly RouletteViewDescriptions _viewDescriptions; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private RoulettePhaseDescription _wasPhase; //Field offset: 0x50
	private bool _isWinnerNumberShown; //Field offset: 0x58
	private readonly Dictionary<Int32, Int32> _rewardByCharacter; //Field offset: 0x60
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"CharacterId", "Reward"})]
	private readonly List<ValueTuple`2<Int32, Int32>> _winners; //Field offset: 0x68

	public RouletteNotificationsUpdater(RouletteEntityModel entityModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, INow now) { }

	private void TryShowRewardNotification() { }

	private void TryShowRollPhaseNotification() { }

	private void TryShowWinningNumberNotification() { }

	public override void Update() { }

}

