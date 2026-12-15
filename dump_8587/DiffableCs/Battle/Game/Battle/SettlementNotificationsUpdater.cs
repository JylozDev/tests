namespace Game.Battle;

public class SettlementNotificationsUpdater : IUpdater
{
	private readonly SettlementModel _settlementModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x20
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x28
	private readonly LocalizedString _unknownOwner; //Field offset: 0x30
	private Nullable<Boolean> _hasOwner; //Field offset: 0x38

	public SettlementNotificationsUpdater(SettlementModel settlementModel, GlobalModel globalModel, NotificationKeys notificationKeys, GlobalLocalizationKeys globalLocalizationKeys, LocalizedString unknownOwner) { }

	public override void Update() { }

}

