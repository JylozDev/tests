namespace System.Text.Unicode;

public sealed class UnicodeRange
{
	[CompilerGenerated]
	private readonly int <FirstCodePoint>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Length>k__BackingField; //Field offset: 0x14

	public int FirstCodePoint
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int Length
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public UnicodeRange(int firstCodePoint, int length) { }

	[NullableContext(1)]
	public static UnicodeRange Create(char firstCharacter, char lastCharacter) { }

	[CompilerGenerated]
	public int get_FirstCodePoint() { }

	[CompilerGenerated]
	public int get_Length() { }

}

