namespace DevToDev.Core.Internal.Services.Implementations;

internal sealed class PeopleService : IPeopleService, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UserParameterEntry, String> <>9__23_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <GetKeys>b__23_1(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public IReadOnlyDictionary<String, UserCardKeyDescription> reservedKeys; //Field offset: 0x18

		public <>c__DisplayClass17_0() { }

		internal bool <GetCustomParams>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		internal bool <GetKeys>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		internal bool <Contains>b__0(UserParameterEntry x) { }

		internal bool <Contains>b__1(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public <>c__DisplayClass25_0() { }

		internal bool <SetNull>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal bool <RemoveNulls>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal bool <Remove>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		internal bool <Clear>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public <>c__DisplayClass29_0() { }

		internal bool <SetValue>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public <>c__DisplayClass30_0() { }

		internal bool <SetValue>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public <>c__DisplayClass31_0() { }

		internal bool <SetValue>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public <>c__DisplayClass32_0() { }

		internal bool <SetValue>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public <>c__DisplayClass33_0() { }

		internal bool <TryGetBool>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public <>c__DisplayClass34_0() { }

		internal bool <TryGetLong>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public <>c__DisplayClass35_0() { }

		internal bool <TryGetDouble>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public <>c__DisplayClass36_0() { }

		internal bool <TryGetString>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string key; //Field offset: 0x18

		public <>c__DisplayClass37_0() { }

		internal bool <TryGetAny>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass39_0() { }

		internal bool <ContainsUpdates>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

		internal bool <ReleaseUpdated>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass41_0() { }

		internal bool <GetEntireParameters>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass42_0() { }

		internal bool <GetUpdatedParameters>b__0(UserParameterEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass44_0() { }

		internal bool <GetUserParametersInfo>b__0(UserParametersInfoEntry x) { }

	}

	private const string CHEATER_KEY = "cheater"; //Field offset: 0x0
	private const string TESTER_KEY = "cheater"; //Field offset: 0x0
	private static String[] RemovedKeys; //Field offset: 0x0
	private IStateManager stateManager; //Field offset: 0x10
	private IRepository<UserParametersInfoEntry> userParametersInfoRepository; //Field offset: 0x18
	private IRepository<UserParameterEntry> userParameterRepository; //Field offset: 0x20
	[CompilerGenerated]
	private Func<Task> OnUserCardChange; //Field offset: 0x28
	[CompilerGenerated]
	private Func<Task> OnClearedCard; //Field offset: 0x30
	[CompilerGenerated]
	private Func<Task> OnFilledCustomParams; //Field offset: 0x38

	public override event Func<Task> OnClearedCard
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Func<Task> OnFilledCustomParams
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Func<Task> OnUserCardChange
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override bool IsNeedToClear
	{
		 get { } //Length: 35
		 set { } //Length: 131
	}

	private static PeopleService() { }

	public PeopleService(IStateManager stateManager, IRepository<UserParametersInfoEntry> userParametersInfoRepository, IRepository<UserParameterEntry> userParameterRepository) { }

	[CompilerGenerated]
	public override void add_OnClearedCard(Func<Task> value) { }

	[CompilerGenerated]
	public override void add_OnFilledCustomParams(Func<Task> value) { }

	[CompilerGenerated]
	public override void add_OnUserCardChange(Func<Task> value) { }

	public override void Clear() { }

	public override void ClearCustomParams() { }

	public override bool Contains(string key) { }

	public override bool ContainsUpdates() { }

	public override bool get_IsNeedToClear() { }

	public override object GetAny(string key) { }

	private IEnumerable<UserParameterEntry> GetCustomParams() { }

	public override long GetCustomParamsCount() { }

	public override IReadOnlyDictionary<String, Object> GetEntireParameters() { }

	public override String[] GetKeys() { }

	public override IReadOnlyDictionary<String, Object> GetUpdatedParameters() { }

	private UserParametersInfoEntry GetUserParametersInfo() { }

	public override void Release() { }

	public override void ReleaseUpdated() { }

	public override bool Remove(string key) { }

	[CompilerGenerated]
	public override void remove_OnClearedCard(Func<Task> value) { }

	[CompilerGenerated]
	public override void remove_OnFilledCustomParams(Func<Task> value) { }

	[CompilerGenerated]
	public override void remove_OnUserCardChange(Func<Task> value) { }

	public override void RemoveNulls() { }

	public override void SendPeopleCard() { }

	public override void set_IsNeedToClear(bool value) { }

	public override void SetNull(string key) { }

	public override bool SetValue(string key, string value) { }

	public override bool SetValue(string key, bool value) { }

	public override bool SetValue(string key, double value) { }

	public override bool SetValue(string key, long value) { }

	private IReadOnlyDictionary<String, Object> ToDictionary(IReadOnlyList<UserParameterEntry> parameters) { }

	public override bool TryGetAny(string key, out object result) { }

	public override bool TryGetBool(string key, out bool result) { }

	public override bool TryGetDouble(string key, out double result) { }

	public override bool TryGetLong(string key, out long result) { }

	public override bool TryGetString(string key, out string result) { }

}

