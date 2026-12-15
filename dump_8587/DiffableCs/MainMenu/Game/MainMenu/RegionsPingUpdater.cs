namespace Game.MainMenu;

public class RegionsPingUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <RefreshPing>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public RegionInfo regionInfo; //Field offset: 0x28
		public RegionsPingUpdater <>4__this; //Field offset: 0x30
		public long now; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40
		private IEnumerator<IPAddress> <>7__wrap1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int _refreshCooldown = 30000; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly IDns _dns; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly IPing _unityPing; //Field offset: 0x28
	private bool _isRequesting; //Field offset: 0x30
	private bool _isInited; //Field offset: 0x31

	public RegionsPingUpdater(GlobalModel globalModel, IDns dns, INow now, IPing unityPing) { }

	[AsyncStateMachine(typeof(<RefreshPing>d__9))]
	private void RefreshPing(RegionInfo regionInfo, long now) { }

	public override void Update() { }

}

