namespace Models.References.PoopPile;

[BinarySerializable]
public class PoopPileConfig
{
	[CompilerGenerated]
	private readonly int <UsersLimit>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <RemovePoopPileTime>k__BackingField; //Field offset: 0x18

	public long RemovePoopPileTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int UsersLimit
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public PoopPileConfig(int usersLimit, long removePoopPileTime) { }

	[CompilerGenerated]
	public long get_RemovePoopPileTime() { }

	[CompilerGenerated]
	public int get_UsersLimit() { }

}

