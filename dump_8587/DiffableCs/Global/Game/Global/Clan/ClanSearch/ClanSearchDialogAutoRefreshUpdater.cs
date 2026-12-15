namespace Game.Global.Clan.ClanSearch;

public class ClanSearchDialogAutoRefreshUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IClanSummaryData, ClanPreviewModel> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ClanPreviewModel <UpdateList>b__7_0(IClanSummaryData clanListItem) { }

	}

	[CompilerGenerated]
	private struct <UpdateList>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanSearchDialogAutoRefreshUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ClanSearchDialogModel _dialogModel; //Field offset: 0x10
	private readonly ClanModel _clanModel; //Field offset: 0x18
	private readonly IRoomConnections _roomConnections; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly IClanSummaryDataCollectionSerializer _serializer; //Field offset: 0x30

	public ClanSearchDialogAutoRefreshUpdater(ClanSearchDialogModel dialogModel, ClanModel clanModel, IRoomConnections roomConnections, INow now) { }

	public override void Update() { }

	[AsyncStateMachine(typeof(<UpdateList>d__7))]
	private void UpdateList() { }

}

