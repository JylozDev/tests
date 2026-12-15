namespace Network;

public abstract class ConnectUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Address", "IsProxy"})]
		public static Func<ValueTuple`2<IPAddress, Boolean>, Boolean> <>9__21_0; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Address", "IsProxy"})]
		public static Func<ValueTuple`2<IPAddress, Boolean>, IPAddress> <>9__21_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <Connect>b__21_0(ValueTuple<IPAddress, Boolean> address) { }

		internal IPAddress <Connect>b__21_1(ValueTuple<IPAddress, Boolean> address) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public ConnectUpdater <>4__this; //Field offset: 0x10
		public string host; //Field offset: 0x18
		public int dnsAttempts; //Field offset: 0x20

		public <>c__DisplayClass27_0() { }

		internal IAwaiter<IEither`2<DnsError, IReadOnlyList`1<IPAddress>>> <GetAddresses>b__0() { }

		internal bool <GetAddresses>b__1(DnsError _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		private struct <<ConnectInternal>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncBuilder<IEither`2<Int32, Unit>> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass28_0 <>4__this; //Field offset: 0x10
			private object <>u__1; //Field offset: 0x18

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public int connectAttempts; //Field offset: 0x10
		public ConnectUpdater <>4__this; //Field offset: 0x18
		public IPAddress address; //Field offset: 0x20
		public int port; //Field offset: 0x28
		public string host; //Field offset: 0x30
		public string destination; //Field offset: 0x38

		public <>c__DisplayClass28_0() { }

		[AsyncStateMachine(typeof(<<ConnectInternal>b__0>d))]
		internal IAwaiter<IEither`2<Int32, Unit>> <ConnectInternal>b__0() { }

		internal bool <ConnectInternal>b__1(int _) { }

	}

	[CompilerGenerated]
	private struct <AttemptWhile>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<TLeft, TRight>> <>t__builder; //Field offset: 0x0
		public ConnectUpdater <>4__this; //Field offset: 0x0
		public TimeSpan delay; //Field offset: 0x0
		public Func<IAwaiter`1<IEither`2<TLeft, TRight>>> awaiter; //Field offset: 0x0
		public Func<TLeft, Boolean> condition; //Field offset: 0x0
		private bool <isFirstAttempt>5__2; //Field offset: 0x0
		private object <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Connect>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ConnectUpdater <>4__this; //Field offset: 0x28
		private bool <isProxy>5__2; //Field offset: 0x30
		private string <host>5__3; //Field offset: 0x38
		private int <port>5__4; //Field offset: 0x40
		private string <destination>5__5; //Field offset: 0x48
		private string <token>5__6; //Field offset: 0x50
		private object <>u__1; //Field offset: 0x58
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Address", "IsProxy"})]
		private Enumerator<ValueTuple<IPAddress, Boolean>> <>7__wrap6; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ConnectInternal>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<String, Unit>> <>t__builder; //Field offset: 0x8
		public ConnectUpdater <>4__this; //Field offset: 0x10
		public IPAddress address; //Field offset: 0x18
		public int port; //Field offset: 0x20
		public string host; //Field offset: 0x28
		public string destination; //Field offset: 0x30
		public bool isProxyAddress; //Field offset: 0x38
		private <>c__DisplayClass28_0 <>8__1; //Field offset: 0x40
		public string peer; //Field offset: 0x48
		public string token; //Field offset: 0x50
		private object <>u__1; //Field offset: 0x58
		private string <reason>5__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetAddresses>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<List`1<IPAddress>> <>t__builder; //Field offset: 0x8
		public ConnectUpdater <>4__this; //Field offset: 0x10
		public string host; //Field offset: 0x18
		private <>c__DisplayClass27_0 <>8__1; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InterruptByTargetChange>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<String, Unit>> <>t__builder; //Field offset: 0x8
		public ConnectUpdater <>4__this; //Field offset: 0x10
		private object <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartHost>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<String, Unit>> <>t__builder; //Field offset: 0x8
		public ConnectUpdater <>4__this; //Field offset: 0x10
		public AddressFamily addressFamily; //Field offset: 0x18
		public string host; //Field offset: 0x20
		public bool isProxyAddress; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string _targetChangedReason = "target_changed"; //Field offset: 0x0
	protected readonly RoomConnectionInfo _connectionInfo; //Field offset: 0x10
	private readonly ClientHost _host; //Field offset: 0x18
	private readonly IPeerConnection _peerConnection; //Field offset: 0x20
	private readonly ConnectionState _connectionState; //Field offset: 0x28
	private readonly NetworkConfig _networkConfig; //Field offset: 0x30
	private readonly IDns _dns; //Field offset: 0x38
	private readonly IPing _unityPing; //Field offset: 0x40
	private readonly ConnectGameLoggerModel _connectGameLoggerModel; //Field offset: 0x48
	private readonly IScheduler _scheduler; //Field offset: 0x50
	private readonly ProxyAddressesModel _proxyAddressesModel; //Field offset: 0x58
	private readonly ISelector<IPAddress> _addressSelector; //Field offset: 0x60
	private readonly bool _isProxyPreferredByCountry; //Field offset: 0x68
	private readonly HashSet<Int32> _analyticsHandledCodes; //Field offset: 0x70
	private readonly IFluentAnalyticsBatchProvider _analyticsBatchProvider; //Field offset: 0x78
	private readonly string _analyticsSessionId; //Field offset: 0x80
	private readonly HashSet<String> _unstableDirectHosts; //Field offset: 0x88
	private string _directAuthorizedHost; //Field offset: 0x90
	private long _directAuthorizedAt; //Field offset: 0x98

	private bool NeedConnect
	{
		private get { } //Length: 129
	}

	protected abstract bool NeedConnectSpecial
	{
		 get { } //Length: 0
	}

	protected ConnectUpdater(ClientHost host, IPeerConnection peerConnection, ConnectionState connectionState, RoomConnectionInfo connectionInfo, NetworkConfig networkConfig, IDns dns, IPing unityPing, ConnectGameLoggerModel connectGameLoggerModel, IScheduler scheduler, ProxyAddressesModel proxyAddressesModel, bool isProxyPreferredByCountry, ISelector<IPAddress> addressSelector, IFluentAnalyticsBatchProvider analyticsBatchProvider, string analyticsSessionId) { }

	[CompilerGenerated]
	private bool <StartHost>b__25_0() { }

	[AsyncStateMachine(typeof(<AttemptWhile>d__32`2))]
	private IAwaiter<IEither`2<TLeft, TRight>> AttemptWhile(Func<IAwaiter`1<IEither`2<TLeft, TRight>>> awaiter, Func<TLeft, Boolean> condition, TimeSpan delay) { }

	protected abstract void AuthorizeFailed() { }

	protected abstract void AuthorizeSucceeded() { }

	[AsyncStateMachine(typeof(<Connect>d__21))]
	private void Connect() { }

	[AsyncStateMachine(typeof(<ConnectInternal>d__28))]
	private IAwaiter<IEither`2<String, Unit>> ConnectInternal(string host, IPAddress address, int port, string destination, string peer, string token, bool isProxyAddress) { }

	private bool get_NeedConnect() { }

	protected abstract bool get_NeedConnectSpecial() { }

	[AsyncStateMachine(typeof(<GetAddresses>d__27))]
	private IAwaiter<List`1<IPAddress>> GetAddresses(string host) { }

	private static long GetNowMs() { }

	private static string GetReason(IValue value) { }

	private IEither<String, Unit> HostStartFailed(string host, bool isProxyAddress, AddressFamily addressFamily, string reason) { }

	[AsyncStateMachine(typeof(<InterruptByTargetChange>d__30))]
	private IAwaiter<IEither`2<String, Unit>> InterruptByTargetChange() { }

	private bool IsTargetChanged(string host, int port, string destination) { }

	private void MarkDirectHostUnstableIfConnectionLostQuickly(string host) { }

	private void RememberAuthorization(string host, bool isProxy) { }

	private void SendConnectionFailed(string host, bool isProxy, string error) { }

	private void SendConnectionSucceeded(string host, bool isProxy) { }

	[AsyncStateMachine(typeof(<StartHost>d__25))]
	private IAwaiter<IEither`2<String, Unit>> StartHost(string host, bool isProxyAddress, AddressFamily addressFamily) { }

	public override void Update() { }

}

