namespace Game.Battle;

public class ClientNotificationsUpdater : IUpdater
{
	private readonly List<ClientNotification> _notifications; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x20
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private readonly UserColorViewDescriptions _userColorViewDescriptions; //Field offset: 0x30
	private readonly BattleModel _battleModel; //Field offset: 0x38
	private readonly IUpdatedEntitiesModel _updatedEntitiesModel; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x50
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x58
	private readonly NotificationError _notificationError; //Field offset: 0x60
	private readonly RouletteViewDescriptions _rouletteViewDescriptions; //Field offset: 0x68
	private readonly DetentionPointsActionTypeViewDescriptions _detentionPointsActionTypeViewDescriptions; //Field offset: 0x70
	private readonly UnlockedSkinsPrefsModel _unlockedSkinsPrefsModel; //Field offset: 0x78

	public ClientNotificationsUpdater(List<ClientNotification> notifications, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, BattleModel battleModel, IUpdatedEntitiesModel updatedEntitiesModel, INow now) { }

	private bool IsHandledByRouletteView(int rouletteEntityId) { }

	public override void Update() { }

}

