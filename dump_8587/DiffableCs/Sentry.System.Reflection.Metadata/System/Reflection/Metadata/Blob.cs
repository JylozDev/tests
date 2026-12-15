namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct Blob
{
	[Nullable(1)]
	internal readonly Byte[] Buffer; //Field offset: 0x0
	internal readonly int Start; //Field offset: 0x8
	[CompilerGenerated]
	private readonly int <Length>k__BackingField; //Field offset: 0xC

	public bool IsDefault
	{
		 get { } //Length: 8
	}

	public int Length
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[NullableContext(1)]
	internal Blob(Byte[] buffer, int start, int length) { }

	public bool get_IsDefault() { }

	[CompilerGenerated]
	public int get_Length() { }

	public ArraySegment<Byte> GetBytes() { }

}

