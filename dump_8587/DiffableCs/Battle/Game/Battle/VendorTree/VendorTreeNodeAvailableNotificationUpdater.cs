namespace Game.Battle.VendorTree;

public class VendorTreeNodeAvailableNotificationUpdater : IUpdater
{
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x10
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly PrisonAccusationDialogModel _dialogModel; //Field offset: 0x28
	private readonly RealmVersion _realmVersion; //Field offset: 0x30
	private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x38
	private readonly Text<String> _notificationText; //Field offset: 0x40
	private bool _wasChecked; //Field offset: 0x48

	public VendorTreeNodeAvailableNotificationUpdater(GlobalNotificationModel globalNotificationModel, PlayerPrefsModel playerPrefsModel, IBattleEntitiesModel battleEntitiesModel, PrisonAccusationDialogModel dialogModel, RealmVersion realmVersion, InventoryItemViewDescriptions inventoryItemViewDescriptions, VendorTreeNodeViewDescriptionsVersions viewDescriptionsVersions) { }

	public override void Update() { }

}

