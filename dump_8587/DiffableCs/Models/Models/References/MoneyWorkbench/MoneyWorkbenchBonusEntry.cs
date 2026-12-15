namespace Models.References.MoneyWorkbench;

[BinarySerializable]
public class MoneyWorkbenchBonusEntry
{
	[CompilerGenerated]
	private readonly int <Amount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Bonus>k__BackingField; //Field offset: 0x14

	public int Amount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int Bonus
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public MoneyWorkbenchBonusEntry(int amount, int bonus) { }

	[CompilerGenerated]
	public int get_Amount() { }

	[CompilerGenerated]
	public int get_Bonus() { }

}

