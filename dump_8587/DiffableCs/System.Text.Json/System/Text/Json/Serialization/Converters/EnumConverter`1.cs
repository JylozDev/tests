namespace System.Text.Json.Serialization.Converters;

internal sealed class EnumConverter : JsonPrimitiveConverter<T>
{
	private sealed class EnumFieldInfo
	{
		private List<EnumFieldInfo<T>> _conflictingFields; //Field offset: 0x0
		[CompilerGenerated]
		private readonly EnumFieldNameKind<T> <Kind>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly ulong <Key>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly string <OriginalName>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly string <JsonName>k__BackingField; //Field offset: 0x0

		public string JsonName
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public ulong Key
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public EnumFieldNameKind<T> Kind
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public string OriginalName
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public EnumFieldInfo(ulong key, EnumFieldNameKind<T> kind, string originalName, string jsonName) { }

		[CompilerGenerated]
		internal static bool <AppendConflictingField>g__ConflictsWith|14_0(EnumFieldInfo<T> current, EnumFieldInfo<T> other) { }

		public void AppendConflictingField(EnumFieldInfo<T> other) { }

		[CompilerGenerated]
		public string get_JsonName() { }

		[CompilerGenerated]
		public ulong get_Key() { }

		[CompilerGenerated]
		public EnumFieldNameKind<T> get_Kind() { }

		[CompilerGenerated]
		public string get_OriginalName() { }

		public EnumFieldInfo<T> GetMatchingField(ReadOnlySpan<Char> input) { }

	}

	private enum EnumFieldNameKind : int
	{
		Default = 0,
		NamingPolicy = 1,
		Attribute = 2,
	}

	private static readonly TypeCode s_enumTypeCode; //Field offset: 0x0
	private static readonly bool s_isSignedEnum; //Field offset: 0x0
	private static readonly bool s_isFlagsEnum; //Field offset: 0x0
	private readonly EnumConverterOptions _converterOptions; //Field offset: 0x0
	private readonly JsonNamingPolicy _namingPolicy; //Field offset: 0x0
	private readonly EnumFieldInfo<T>[] _enumFieldInfo; //Field offset: 0x0
	private readonly Dictionary<String, EnumFieldInfo<T>> _enumFieldInfoIndex; //Field offset: 0x0
	private readonly ConcurrentDictionary<UInt64, JsonEncodedText> _nameCacheForWriting; //Field offset: 0x0
	private readonly ConcurrentDictionary<String, UInt64> _nameCacheForReading; //Field offset: 0x0

	private static EnumConverter`1() { }

	public EnumConverter`1(EnumConverterOptions converterOptions, JsonNamingPolicy namingPolicy, JsonSerializerOptions options) { }

	[CompilerGenerated]
	private void <.ctor>g__AddToEnumFieldIndex|10_0(EnumFieldInfo<T> fieldInfo) { }

	[CompilerGenerated]
	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2090:UnrecognizedReflectionPattern", Justification = "Enum fields are always preserved by trimming.")]
	internal static IEnumerable<FieldInfo> <ResolveEnumFields>g__GetFields|23_0() { }

	private static T ConvertFromUInt64(ulong value) { }

	private static long ConvertToInt64(T value) { }

	private static ulong ConvertToUInt64(T value) { }

	private string FormatEnumAsString(ulong key, T value, JsonNamingPolicy dictionaryKeyPolicy) { }

	private bool IsDefinedValueOrCombinationOfValues(ulong key) { }

	private static int PopCount(ulong value) { }

	public virtual T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	internal virtual T ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) { }

	private static string ResolveAndValidateJsonName(string name, JsonNamingPolicy namingPolicy, EnumFieldNameKind<T> kind) { }

	private static EnumFieldInfo<T>[] ResolveEnumFields(JsonNamingPolicy namingPolicy) { }

	private static EnumFieldInfo<T>[] TopologicalSortEnumFields(EnumFieldInfo<T>[] enumFields) { }

	private bool TryParseEnumFromString(ref Utf8JsonReader reader, out T result) { }

	private bool TryParseNamedEnum(string source, out T result) { }

	public virtual void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}

