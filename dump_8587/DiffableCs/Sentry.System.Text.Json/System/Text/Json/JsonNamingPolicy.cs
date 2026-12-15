namespace System.Text.Json;

[Nullable(0)]
[NullableContext(1)]
internal abstract class JsonNamingPolicy
{
	[CompilerGenerated]
	private static readonly JsonNamingPolicy <CamelCase>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly JsonNamingPolicy <SnakeCaseLower>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly JsonNamingPolicy <SnakeCaseUpper>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly JsonNamingPolicy <KebabCaseLower>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly JsonNamingPolicy <KebabCaseUpper>k__BackingField; //Field offset: 0x20

	public static JsonNamingPolicy CamelCase
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public static JsonNamingPolicy KebabCaseLower
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static JsonNamingPolicy KebabCaseUpper
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static JsonNamingPolicy SnakeCaseLower
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static JsonNamingPolicy SnakeCaseUpper
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static JsonNamingPolicy() { }

	protected JsonNamingPolicy() { }

	public abstract string ConvertName(string name) { }

	[CompilerGenerated]
	public static JsonNamingPolicy get_CamelCase() { }

	[CompilerGenerated]
	public static JsonNamingPolicy get_KebabCaseLower() { }

	[CompilerGenerated]
	public static JsonNamingPolicy get_KebabCaseUpper() { }

	[CompilerGenerated]
	public static JsonNamingPolicy get_SnakeCaseLower() { }

	[CompilerGenerated]
	public static JsonNamingPolicy get_SnakeCaseUpper() { }

}

