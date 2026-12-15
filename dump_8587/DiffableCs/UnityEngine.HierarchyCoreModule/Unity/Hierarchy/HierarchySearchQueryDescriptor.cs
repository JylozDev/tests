namespace Unity.Hierarchy;

[NativeAsStruct]
[NativeHeader("Modules/HierarchyCore/Public/HierarchySearch.h")]
[RequiredByNativeCode]
public sealed class HierarchySearchQueryDescriptor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HierarchySearchFilter, Boolean> <>9__36_0; //Field offset: 0x8
		public static Func<HierarchySearchFilter, Boolean> <>9__36_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__36_0(HierarchySearchFilter f) { }

		internal bool <.ctor>b__36_1(HierarchySearchFilter f) { }

	}

	[NoAutoStaticsCleanup]
	private static readonly HashSet<String> s_SystemFilters; //Field offset: 0x0
	[NoAutoStaticsCleanup]
	private static readonly HierarchySearchQueryDescriptor s_Empty; //Field offset: 0x8
	[NoAutoStaticsCleanup]
	private static readonly HierarchySearchQueryDescriptor s_InvalidQuery; //Field offset: 0x10
	private string m_Query; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private HierarchySearchFilter[] <SystemFilters>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private HierarchySearchFilter[] <Filters>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private String[] <TextValues>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <Strict>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <Invalid>k__BackingField; //Field offset: 0x31

	public private HierarchySearchFilter[] Filters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool Invalid
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Query
	{
		 get { } //Length: 168
	}

	public bool Strict
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private HierarchySearchFilter[] SystemFilters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private String[] TextValues
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static HierarchySearchQueryDescriptor() { }

	public HierarchySearchQueryDescriptor(HierarchySearchFilter[] filters = null, String[] textValues = null) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.HierarchyModule"})]
	internal string BuildFilterQuery() { }

	internal string BuildQuery() { }

	internal string BuildSystemFilterQuery() { }

	internal string BuildTextQuery() { }

	[CompilerGenerated]
	public HierarchySearchFilter[] get_Filters() { }

	public string get_Query() { }

	[CompilerGenerated]
	public HierarchySearchFilter[] get_SystemFilters() { }

	[CompilerGenerated]
	public String[] get_TextValues() { }

	[CompilerGenerated]
	private void set_Filters(HierarchySearchFilter[] value) { }

	[CompilerGenerated]
	public void set_Invalid(bool value) { }

	[CompilerGenerated]
	public void set_Strict(bool value) { }

	[CompilerGenerated]
	private void set_SystemFilters(HierarchySearchFilter[] value) { }

	[CompilerGenerated]
	private void set_TextValues(String[] value) { }

	public virtual string ToString() { }

	private static T[] Where(IEnumerable<T> src, Func<T, Boolean> pred) { }

}

