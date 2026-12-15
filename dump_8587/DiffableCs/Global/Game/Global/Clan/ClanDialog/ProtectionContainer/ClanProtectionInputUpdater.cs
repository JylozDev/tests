namespace Game.Global.Clan.ClanDialog.ProtectionContainer;

public class ClanProtectionInputUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanRankDescription, Boolean> <>9__12_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <OnClickChangeTime>b__12_1(ClanRankDescription rank) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public ClanProtectionInputUpdater <>4__this; //Field offset: 0x10
		public SliderTimeModel modalSliderTimeModel; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal void <OnClickChangeTime>b__0() { }

	}

	[CompilerGenerated]
	private struct <ChangeStartOffsetIndex>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanProtectionInputUpdater <>4__this; //Field offset: 0x28
		public int newOffset; //Field offset: 0x30
		private Message <message>5__2; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x18
	private readonly IUpdater _conquestObjectsUpdater; //Field offset: 0x20
	private readonly IUpdater _sectorsUpdater; //Field offset: 0x28
	private readonly IRoomConnection _regionRoomConnection; //Field offset: 0x30
	private readonly InputActions _inputActions; //Field offset: 0x38
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x40
	private ProtectionContext _protectionContext; //Field offset: 0x48
	private bool _isRequesting; //Field offset: 0x50

	public ClanProtectionInputUpdater(GlobalModel globalModel, ClickableItemsModel<EnumValue`1<ClanConquestObjectTypeDescription>> protectionsClickableModel, ClickableItemsModel<EnumValue`1<SectorDescription>> protectionsSectorsClickableModel, GlobalLocalizationKeys globalLocalizationKeys, IRoomConnection regionRoomConnection, InputActions inputActions) { }

	[AsyncStateMachine(typeof(<ChangeStartOffsetIndex>d__13))]
	private void ChangeStartOffsetIndex(int newOffset) { }

	private void OnClickChangeTime(int currentOffset) { }

	private void OnClickConquestObjectChangeTime(EnumValue<ClanConquestObjectTypeDescription> descriptionValue) { }

	private void OnClickSectorChangeTime(EnumValue<SectorDescription> descriptionValue) { }

	public override void Update() { }

}

