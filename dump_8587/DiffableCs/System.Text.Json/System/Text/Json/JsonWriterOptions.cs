namespace System.Text.Json;

[Nullable(0)]
[NullableContext(1)]
public struct JsonWriterOptions
{
	private static readonly string s_alternateNewLine; //Field offset: 0x0
	private int _maxDepth; //Field offset: 0x0
	private int _optionsMask; //Field offset: 0x4
	[CompilerGenerated]
	private JavaScriptEncoder <Encoder>k__BackingField; //Field offset: 0x8

	[Nullable(2)]
	public JavaScriptEncoder Encoder
	{
		[CompilerGenerated]
		[IsReadOnly]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public char IndentCharacter
	{
		[IsReadOnly]
		 get { } //Length: 19
		 set { } //Length: 165
	}

	public bool Indented
	{
		 get { } //Length: 7
		 set { } //Length: 25
	}

	internal bool IndentedOrNotSkipValidation
	{
		internal get { } //Length: 11
	}

	public int IndentSize
	{
		[IsReadOnly]
		 get { } //Length: 96
		 set { } //Length: 210
	}

	public int MaxDepth
	{
		[IsReadOnly]
		 get { } //Length: 3
		 set { } //Length: 74
	}

	public string NewLine
	{
		 get { } //Length: 102
		 set { } //Length: 245
	}

	public bool SkipValidation
	{
		 get { } //Length: 8
		 set { } //Length: 25
	}

	private static JsonWriterOptions() { }

	private static int EncodeIndentSize(int value) { }

	[CompilerGenerated]
	[IsReadOnly]
	[NullableContext(2)]
	public JavaScriptEncoder get_Encoder() { }

	[IsReadOnly]
	public char get_IndentCharacter() { }

	public bool get_Indented() { }

	internal bool get_IndentedOrNotSkipValidation() { }

	[IsReadOnly]
	public int get_IndentSize() { }

	[IsReadOnly]
	public int get_MaxDepth() { }

	public string get_NewLine() { }

	public bool get_SkipValidation() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Encoder(JavaScriptEncoder value) { }

	public void set_IndentCharacter(char value) { }

	public void set_Indented(bool value) { }

	public void set_IndentSize(int value) { }

	public void set_MaxDepth(int value) { }

	public void set_NewLine(string value) { }

	public void set_SkipValidation(bool value) { }

}

