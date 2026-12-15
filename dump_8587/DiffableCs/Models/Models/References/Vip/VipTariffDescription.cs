namespace Models.References.Vip;

[BinarySerializable]
public class VipTariffDescription : EnumItem
{
	[CompilerGenerated]
	private readonly long <DurationMs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <CryptoCoinsPrice>k__BackingField; //Field offset: 0x28

	public int CryptoCoinsPrice
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long DurationMs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VipTariffDescription(string id, int index, long durationMs, int cryptoCoinsPrice) { }

	[CompilerGenerated]
	public int get_CryptoCoinsPrice() { }

	[CompilerGenerated]
	public long get_DurationMs() { }

}

