namespace DevToDev.Core.Internal.Backends.Responses.Config;

internal sealed class ExcludeEvents
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public Dictionary<String, IReadOnlyList`1<Object>> events; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_1
	{
		public JProperty property; //Field offset: 0x10
		public <>c__DisplayClass12_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass12_1() { }

		internal void <.ctor>b__0(JArray jsonArray) { }

	}

	[CompilerGenerated]
	private bool <All>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<Int64> <Version>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<String, IReadOnlyList`1<Object>> <Events>k__BackingField; //Field offset: 0x28

	public private bool All
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public IReadOnlyDictionary<String, IReadOnlyList`1<Object>> Events
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private Nullable<Int64> Version
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ExcludeEvents() { }

	public ExcludeEvents(string json) { }

	[CompilerGenerated]
	public bool get_All() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<String, IReadOnlyList`1<Object>> get_Events() { }

	[CompilerGenerated]
	public Nullable<Int64> get_Version() { }

	public JObject GetJson() { }

	[CompilerGenerated]
	private void set_All(bool value) { }

	[CompilerGenerated]
	private void set_Version(Nullable<Int64> value) { }

}

