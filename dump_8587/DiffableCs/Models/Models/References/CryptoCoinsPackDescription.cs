namespace Models.References;

[BinarySerializable]
public class CryptoCoinsPackDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <CryptoCoinsCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <BaseCryptoCoinsCount>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <BonusCryptoCoinsCount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <Discount>k__BackingField; //Field offset: 0x2C

	public int BaseCryptoCoinsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int BonusCryptoCoinsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int CryptoCoinsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float Discount
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CryptoCoinsPackDescription(string id, int index, int baseCryptoCoinsCount, int bonusCryptoCoinsCount, float discount) { }

	[CompilerGenerated]
	public int get_BaseCryptoCoinsCount() { }

	[CompilerGenerated]
	public int get_BonusCryptoCoinsCount() { }

	[CompilerGenerated]
	public int get_CryptoCoinsCount() { }

	[CompilerGenerated]
	public float get_Discount() { }

}

