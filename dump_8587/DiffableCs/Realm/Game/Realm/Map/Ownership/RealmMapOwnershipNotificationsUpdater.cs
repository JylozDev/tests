namespace Game.Realm.Map.Ownership;

public class RealmMapOwnershipNotificationsUpdater : IUpdater
{
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x10
	private readonly RealmMapOwnershipChangesModel _realmMapOwnershipChangesModel; //Field offset: 0x18
	private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions; //Field offset: 0x20
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x28
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x30
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x38
	private readonly RealmVersion _realmVersion; //Field offset: 0x40

	public RealmMapOwnershipNotificationsUpdater(GlobalModel globalModel, RealmModel realmModel, ClanEmblemViewDescriptions clanEmblemViewDescriptions, SectorsViewDescription sectorsViewDescription) { }

	private bool HasNewSettlementAboveCurrentTier() { }

	private bool ShowNewSectorNotifications() { }

	private void ShowNewSettlementNotification() { }

	public override void Update() { }

}

