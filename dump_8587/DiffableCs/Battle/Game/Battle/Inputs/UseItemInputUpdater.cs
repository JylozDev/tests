namespace Game.Battle.Inputs;

public class UseItemInputUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntities; //Field offset: 0x18
	private readonly InputModel _useItemModel; //Field offset: 0x20
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotification; //Field offset: 0x30
	private readonly UsableItemNotificationKeys _usableItemNotificationKeys; //Field offset: 0x38
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x40
	private readonly InBattleSettingsModel _inBattleSettingsModel; //Field offset: 0x48
	private readonly ISetNow _now; //Field offset: 0x50
	private bool _isTriggered; //Field offset: 0x58

	public UseItemInputUpdater(BattleModel battle, GlobalModel globalModel, BattleScreenContent content) { }

	private void HandleThrowableItemHoldInput(BattleCharacterModel playerModel) { }

	private void HandleThrowableItemReleaseInput(BattleCharacterModel playerModel) { }

	private void HandleUsableItemInput(UsableItemDescription item, BattleCharacterModel playerModel) { }

	private void TryThrowFromInventory(BattleCharacterModel playerModel) { }

	private void TryUseFromInventory(BattleCharacterModel playerModel) { }

	public override void Update() { }

	private void UpdatePocket(BattleCharacterModel playerModel, bool isTriggered, bool isPressEvent, SelectedQuickSlotModel quickSlot) { }

	private void UpdateWeapon(BattleCharacterModel playerModel) { }

}

