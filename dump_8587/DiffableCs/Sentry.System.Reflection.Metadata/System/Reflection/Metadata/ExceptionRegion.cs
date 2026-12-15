namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ExceptionRegion
{
	private readonly ExceptionRegionKind _kind; //Field offset: 0x0
	private readonly int _tryOffset; //Field offset: 0x4
	private readonly int _tryLength; //Field offset: 0x8
	private readonly int _handlerOffset; //Field offset: 0xC
	private readonly int _handlerLength; //Field offset: 0x10
	private readonly int _classTokenOrFilterOffset; //Field offset: 0x14

	public EntityHandle CatchType
	{
		 get { } //Length: 13
	}

	public int FilterOffset
	{
		 get { } //Length: 16
	}

	public int HandlerLength
	{
		 get { } //Length: 95
	}

	public int HandlerOffset
	{
		 get { } //Length: 4
	}

	public ExceptionRegionKind Kind
	{
		 get { } //Length: 4
	}

	public int TryLength
	{
		 get { } //Length: 4
	}

	public int TryOffset
	{
		 get { } //Length: 4
	}

	internal ExceptionRegion(ExceptionRegionKind kind, int tryOffset, int tryLength, int handlerOffset, int handlerLength, int classTokenOrFilterOffset) { }

	public EntityHandle get_CatchType() { }

	public int get_FilterOffset() { }

	public int get_HandlerLength() { }

	public int get_HandlerOffset() { }

	public ExceptionRegionKind get_Kind() { }

	public int get_TryLength() { }

	public int get_TryOffset() { }

}

