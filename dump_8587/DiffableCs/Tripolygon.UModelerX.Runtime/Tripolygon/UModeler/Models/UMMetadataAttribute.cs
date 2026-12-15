namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::All (32767), AllowMultiple = True)]
public class UMMetadataAttribute : Attribute
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Attribute, UMMetadataAttribute> <>9__8_0; //Field offset: 0x8
		public static Func<UMMetadataAttribute, String> <>9__8_1; //Field offset: 0x10
		public static Func<UMMetadataAttribute, Object> <>9__8_2; //Field offset: 0x18
		public static Func<Attribute, UMMetadataAttribute> <>9__9_0; //Field offset: 0x20
		public static Func<UMMetadataAttribute, String> <>9__9_1; //Field offset: 0x28
		public static Func<UMMetadataAttribute, Object> <>9__9_2; //Field offset: 0x30
		public static Func<KeyValuePair`2<String, Object>, String> <>9__10_0; //Field offset: 0x38
		public static Func<KeyValuePair`2<String, Object>, Object> <>9__10_1; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal UMMetadataAttribute <GetMetadata>b__8_0(Attribute item) { }

		internal string <GetMetadata>b__8_1(UMMetadataAttribute item) { }

		internal object <GetMetadata>b__8_2(UMMetadataAttribute item) { }

		internal UMMetadataAttribute <GetMetadata>b__9_0(Attribute item) { }

		internal string <GetMetadata>b__9_1(UMMetadataAttribute item) { }

		internal object <GetMetadata>b__9_2(UMMetadataAttribute item) { }

		internal string <Merge>b__10_0(KeyValuePair<String, Object> item) { }

		internal object <Merge>b__10_1(KeyValuePair<String, Object> item) { }

	}

	private static readonly Dictionary<String, Object> empty; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Key>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly object <Value>k__BackingField; //Field offset: 0x18

	internal static IReadOnlyDictionary<String, Object> Empty
	{
		internal get { } //Length: 78
	}

	public string Key
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public object Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static UMMetadataAttribute() { }

	public UMMetadataAttribute(string key, object value) { }

	internal static IReadOnlyDictionary<String, Object> get_Empty() { }

	[CompilerGenerated]
	public string get_Key() { }

	[CompilerGenerated]
	public object get_Value() { }

	public static IReadOnlyDictionary<String, Object> GetMetadata(Type type) { }

	public static IReadOnlyDictionary<String, Object> GetMetadata(MemberInfo memberInfo) { }

	public static IReadOnlyDictionary<String, Object> Merge(IReadOnlyDictionary<String, Object> metadata1, IReadOnlyDictionary<String, Object> metadata2) { }

}

