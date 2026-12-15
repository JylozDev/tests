namespace Models.References.Steam;

[BinarySerializable]
public class SteamCurrencyDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <AmountStep>k__BackingField; //Field offset: 0x20

	public int AmountStep
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public SteamCurrencyDescription(string id, int index, int amountStep) { }

	[CompilerGenerated]
	public int get_AmountStep() { }

}

