namespace System.Text.Json;

public struct JsonReaderOptions
{
	private int _maxDepth; //Field offset: 0x0
	private JsonCommentHandling _commentHandling; //Field offset: 0x4
	[CompilerGenerated]
	private bool <AllowTrailingCommas>k__BackingField; //Field offset: 0x5
	[CompilerGenerated]
	private bool <AllowMultipleValues>k__BackingField; //Field offset: 0x6

	public bool AllowMultipleValues
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public bool AllowTrailingCommas
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public JsonCommentHandling CommentHandling
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 77
	}

	public int MaxDepth
	{
		[IsReadOnly]
		 get { } //Length: 3
		 set { } //Length: 74
	}

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AllowMultipleValues() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AllowTrailingCommas() { }

	[IsReadOnly]
	public JsonCommentHandling get_CommentHandling() { }

	[IsReadOnly]
	public int get_MaxDepth() { }

	[CompilerGenerated]
	public void set_AllowTrailingCommas(bool value) { }

	public void set_CommentHandling(JsonCommentHandling value) { }

	public void set_MaxDepth(int value) { }

}

