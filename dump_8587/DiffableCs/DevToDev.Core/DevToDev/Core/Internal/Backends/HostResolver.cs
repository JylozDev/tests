namespace DevToDev.Core.Internal.Backends;

internal sealed class HostResolver : IHostResolver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Boolean> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__6_0(string x) { }

	}

	private readonly string primaryHost; //Field offset: 0x10
	private readonly string primaryPathPrefix; //Field offset: 0x18
	private readonly IReadOnlyList<String> fallbackHosts; //Field offset: 0x20
	private readonly object syncRoot; //Field offset: 0x28
	private int activeIndex; //Field offset: 0x30
	private bool exhaustionLogged; //Field offset: 0x34

	public override bool HasFallbacks
	{
		 get { } //Length: 76
	}

	private int TotalHostsCount
	{
		private get { } //Length: 73
	}

	public HostResolver(string primary, string primaryPathPrefix = null, IEnumerable<String> fallbacks = null) { }

	public override void ClearExhaustion() { }

	public override string CurrentHost() { }

	public override string CurrentPathPrefix() { }

	public override bool get_HasFallbacks() { }

	private int get_TotalHostsCount() { }

	private string GetHostAt(int index) { }

	public override bool MarkExhaustionIfNeeded() { }

	public override void Reset() { }

	public override HostSwitchResult SwitchToNextHost(string failedHost) { }

}

