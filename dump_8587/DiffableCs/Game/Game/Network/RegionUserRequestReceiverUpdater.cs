namespace Game.Network;

public class RegionUserRequestReceiverUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IClanSummaryData, ClanPreviewModel> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ClanPreviewModel <Update>b__13_0(IClanSummaryData clanListItem) { }

	}

	private readonly IRoomConnection _connection; //Field offset: 0x10
	private readonly IData _regionUserData; //Field offset: 0x18
	private readonly RegionUserNotificationModel _regionUserNotificationModel; //Field offset: 0x20
	private readonly ReceivedRequestsModel _receivedRequestsModel; //Field offset: 0x28
	private readonly IDelayedResponsesModel _delayedResponsesModel; //Field offset: 0x30
	private readonly ClanSearchDialogModel _clanSearchDialogModel; //Field offset: 0x38
	private readonly IReadClientNotificationSerializer _readClientNotificationSerializer; //Field offset: 0x40
	private readonly ClientServerShiftModel _shiftModel; //Field offset: 0x48
	private readonly List<ClientNotification> _readClientNotifications; //Field offset: 0x50
	private readonly IClanSummaryDataCollectionSerializer _clanSummaryDataCollectionSerializer; //Field offset: 0x58
	private readonly RealmInfoData _realmInfoData; //Field offset: 0x60
	private readonly RealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x68

	public RegionUserRequestReceiverUpdater(IRoomConnection connection, IData regionUserData, RealmInfoData realmInfoData, RealmInfoSourceModel realmInfoSourceModel, UserTimeModel timeModel, RegionUserNotificationModel regionUserNotificationModel, ReceivedRequestsModel receivedRequestsModel, IDelayedResponsesModel delayedResponsesModel, ClanSearchDialogModel clanSearchDialogModel) { }

	private void AddClientServerShift(long serverTs, long clientReceiveTs, long rtt) { }

	private void ReadDiff(IBinaryReadStream stream, long ts, int rtt) { }

	private static RealmInfoSource ReadRealmInfoSources(IBinaryReadStream stream) { }

	private long ReadTs(IBinaryReadStream stream) { }

	private void ReadWhole(IBinaryReadStream stream, long ts, int rtt) { }

	private void ResetTime(long serverTs, long clientReceiveTs, int rtt) { }

	public override void Update() { }

}

