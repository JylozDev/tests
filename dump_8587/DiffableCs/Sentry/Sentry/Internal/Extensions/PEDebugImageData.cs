namespace Sentry.Internal.Extensions;

[Nullable(0)]
[NullableContext(2)]
internal sealed class PEDebugImageData
{
	[CompilerGenerated]
	private string <ImageAddress>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<Int64> <ImageSize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <DebugId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <DebugChecksum>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <DebugFile>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <CodeId>k__BackingField; //Field offset: 0x40

	public string CodeId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string DebugChecksum
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string DebugFile
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string DebugId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string ImageAddress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<Int64> ImageSize
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(1)]
	public string Type
	{
		[NullableContext(1)]
		 get { } //Length: 44
	}

	public PEDebugImageData() { }

	[CompilerGenerated]
	public string get_CodeId() { }

	[CompilerGenerated]
	public string get_DebugChecksum() { }

	[CompilerGenerated]
	public string get_DebugFile() { }

	[CompilerGenerated]
	public string get_DebugId() { }

	[CompilerGenerated]
	public string get_ImageAddress() { }

	[CompilerGenerated]
	public Nullable<Int64> get_ImageSize() { }

	[NullableContext(1)]
	public string get_Type() { }

	[CompilerGenerated]
	public void set_CodeId(string value) { }

	[CompilerGenerated]
	public void set_DebugChecksum(string value) { }

	[CompilerGenerated]
	public void set_DebugFile(string value) { }

	[CompilerGenerated]
	public void set_DebugId(string value) { }

	[CompilerGenerated]
	public void set_ImageAddress(string value) { }

	[CompilerGenerated]
	public void set_ImageSize(Nullable<Int64> value) { }

}

