namespace DevToDev.Analytics.ABTest;

[DefaultMember("Item")]
public sealed class DTDRemoteConfigCollection : IEnumerable<KeyValuePair`2<String, DTDRemoteConfigValue>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, Object>, String> <>9__4_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, Object>, DTDRemoteConfigValue> <>9__4_1; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, Object>, String> <>9__7_0; //Field offset: 0x18
		public static Func<KeyValuePair`2<String, Object>, DTDRemoteConfigValue> <>9__7_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal string <Reset>b__7_0(KeyValuePair<String, Object> pair) { }

		internal DTDRemoteConfigValue <Reset>b__7_1(KeyValuePair<String, Object> pair) { }

		internal string <SetRemoteConfig>b__4_0(KeyValuePair<String, Object> pair) { }

		internal DTDRemoteConfigValue <SetRemoteConfig>b__4_1(KeyValuePair<String, Object> pair) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public DTDRemoteConfigValue value; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal bool <ContainsValue>b__0(DTDRemoteConfigValue v) { }

		internal bool <ContainsValue>b__1(DTDRemoteConfigValue v) { }

	}

	[CompilerGenerated]
	private sealed class <EnumerateMerged>d__10 : IEnumerable<KeyValuePair`2<String, DTDRemoteConfigValue>>, IEnumerable, IEnumerator<KeyValuePair`2<String, DTDRemoteConfigValue>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<String, DTDRemoteConfigValue> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		public DTDRemoteConfigCollection <>4__this; //Field offset: 0x30
		private HashSet<String> <seen>5__2; //Field offset: 0x38
		private Enumerator<String, DTDRemoteConfigValue> <>7__wrap2; //Field offset: 0x40

		private override KeyValuePair<String, DTDRemoteConfigValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,DevToDev.Analytics.ABTest.DTDRemoteConfigValue>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 69
		}

		[DebuggerHidden]
		public <EnumerateMerged>d__10(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<KeyValuePair`2<String, DTDRemoteConfigValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,DevToDev.Analytics.ABTest.DTDRemoteConfigValue>>.GetEnumerator() { }

		[DebuggerHidden]
		private override KeyValuePair<String, DTDRemoteConfigValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,DevToDev.Analytics.ABTest.DTDRemoteConfigValue>>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private Dictionary<String, DTDRemoteConfigValue> remoteConfig; //Field offset: 0x10
	private Dictionary<String, DTDRemoteConfigValue> testExperimentConfig; //Field offset: 0x18
	private Dictionary<String, Object> defaults; //Field offset: 0x20

	public DTDRemoteConfigValue Item
	{
		 get { } //Length: 256
	}

	public ICollection<String> Keys
	{
		 get { } //Length: 711
	}

	public int Size
	{
		 get { } //Length: 212
	}

	public ICollection<DTDRemoteConfigValue> Values
	{
		 get { } //Length: 719
	}

	public DTDRemoteConfigCollection() { }

	[CompilerGenerated]
	private bool <SetDefaults>b__8_0(KeyValuePair<String, Object> item) { }

	public bool ContainsKey(string key) { }

	public bool ContainsValue(DTDRemoteConfigValue value) { }

	[IteratorStateMachine(typeof(<EnumerateMerged>d__10))]
	private IEnumerable<KeyValuePair`2<String, DTDRemoteConfigValue>> EnumerateMerged() { }

	public DTDRemoteConfigValue get_Item(string key) { }

	public ICollection<String> get_Keys() { }

	public int get_Size() { }

	public ICollection<DTDRemoteConfigValue> get_Values() { }

	internal Dictionary<String, Object> GetDefaults() { }

	public override IEnumerator<KeyValuePair`2<String, DTDRemoteConfigValue>> GetEnumerator() { }

	public bool HasKey(string key) { }

	public bool IsEmpty() { }

	internal void Reset() { }

	internal void ResetTestExperimentConfig() { }

	internal void SetDefaults(Dictionary<String, Object> userDefaults) { }

	internal void SetRemoteConfig(Dictionary<String, DTDRemoteConfigValue> config) { }

	internal void SetTestExperimentConfig(Dictionary<String, DTDRemoteConfigValue> config) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

