namespace Game.Global.PopupNotificationDialog;

public class NewRealmNotificationUpdater : IUpdater
{
	private readonly IRealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x10
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x18
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x20
	private readonly HashSet<Int32> _knownRealmIds; //Field offset: 0x28
	private readonly List<LastCreatedRealmData> _newRealms; //Field offset: 0x30
	private bool _wasInit; //Field offset: 0x38

	public NewRealmNotificationUpdater(GlobalModel globalModel) { }

	private void AddNewRealms(LastCreatedRealmsData lastCreatedRealms) { }

	private void FillKnownRealms(LastCreatedRealmsData lastCreatedRealms) { }

	public override void Update() { }

}

