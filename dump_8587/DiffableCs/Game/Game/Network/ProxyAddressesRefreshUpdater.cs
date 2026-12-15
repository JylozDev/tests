namespace Game.Network;

public class ProxyAddressesRefreshUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <Refresh>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ProxyAddressesRefreshUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ProxyConfigProvider _proxyConfigProvider; //Field offset: 0x10
	private readonly List<String> _proxyConfigUrls; //Field offset: 0x18
	private readonly ProxyAddressesModel _proxyAddressesModel; //Field offset: 0x20
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x28
	private bool _wasInBattle; //Field offset: 0x30

	public ProxyAddressesRefreshUpdater(ProxyConfigProvider proxyConfigProvider, List<String> proxyConfigUrls, ProxyAddressesModel proxyAddressesModel, RegionUserBattleRoomModel battleRoomModel) { }

	[AsyncStateMachine(typeof(<Refresh>d__7))]
	private void Refresh() { }

	public override void Update() { }

}

