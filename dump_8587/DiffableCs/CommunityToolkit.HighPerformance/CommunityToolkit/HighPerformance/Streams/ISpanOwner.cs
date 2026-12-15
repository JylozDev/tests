namespace CommunityToolkit.HighPerformance.Streams;

internal interface ISpanOwner
{

	public int Length
	{
		 get { } //Length: 0
	}

	public Memory<Byte> Memory
	{
		 get { } //Length: 0
	}

	public Span<Byte> Span
	{
		 get { } //Length: 0
	}

	public int get_Length() { }

	public Memory<Byte> get_Memory() { }

	public Span<Byte> get_Span() { }

}

