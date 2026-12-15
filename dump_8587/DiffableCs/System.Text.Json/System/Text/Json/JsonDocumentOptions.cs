namespace System.Text.Json;

public struct JsonDocumentOptions
{
	private int _maxDepth; //Field offset: 0x0
	private JsonCommentHandling _commentHandling; //Field offset: 0x4
	[CompilerGenerated]
	private bool <AllowTrailingCommas>k__BackingField; //Field offset: 0x5
	[CompilerGenerated]
	private bool <AllowDuplicateProperties>k__BackingField; //Field offset: 0x6

	public bool AllowDuplicateProperties
	{
		 get { } //Length: 8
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
	}

	public int MaxDepth
	{
		[IsReadOnly]
		 get { } //Length: 3
	}

	public bool get_AllowDuplicateProperties() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AllowTrailingCommas() { }

	[IsReadOnly]
	public JsonCommentHandling get_CommentHandling() { }

	[IsReadOnly]
	public int get_MaxDepth() { }

	internal JsonReaderOptions GetReaderOptions() { }

	[CompilerGenerated]
	public void set_AllowTrailingCommas(bool value) { }

}

