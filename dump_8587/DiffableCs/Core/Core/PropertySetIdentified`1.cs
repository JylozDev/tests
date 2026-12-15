namespace Core;

public static class PropertySetIdentified
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public Type dataType; //Field offset: 0x0

		public <>c__DisplayClass11_0() { }

		internal bool <CollectMembers>b__0(PropertyInfo x) { }

		internal bool <CollectMembers>b__1(FieldInfo x) { }

	}

	private static readonly TData[] _properties; //Field offset: 0x0
	private static readonly string _containerClassName; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly String[] <IDs>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly String[] <Names>k__BackingField; //Field offset: 0x0

	public static String[] IDs
	{
		[CompilerGenerated]
		 get { } //Length: 155
	}

	public static String[] Names
	{
		[CompilerGenerated]
		 get { } //Length: 155
	}

	public static IReadOnlyList<TData> Properties
	{
		 get { } //Length: 153
	}

	private static PropertySetIdentified`1() { }

	private static List<MemberInfo> CollectMembers(Type containerType, Type dataType) { }

	[CompilerGenerated]
	public static String[] get_IDs() { }

	[CompilerGenerated]
	public static String[] get_Names() { }

	public static IReadOnlyList<TData> get_Properties() { }

	public static int IndexOf(string id) { }

	public static string NameOf(string id) { }

	public static TData Property(string id) { }

	public static string PropertyName(TData value) { }

	public static string PropertyName(string id) { }

	public static string PropertyNameOrNull(TData value) { }

	public static string PropertyNameOrNull(string id) { }

	public static TData PropertyOrDefault(string id) { }

	public static bool TryGetProperty(string id, out TData result) { }

}

