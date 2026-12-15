namespace Models.References.Clan;

[BinarySerializable]
public class ClanTransactionCoinsConfig
{
	[CompilerGenerated]
	private readonly int <MaxClanTransactionCoinsNumber>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxClanTransactionCoinsCount>k__BackingField; //Field offset: 0x14

	public int MaxClanTransactionCoinsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxClanTransactionCoinsNumber
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public ClanTransactionCoinsConfig(int maxClanTransactionCoinsNumber) { }

	[CompilerGenerated]
	public int get_MaxClanTransactionCoinsCount() { }

	[CompilerGenerated]
	public int get_MaxClanTransactionCoinsNumber() { }

	public void Increase(IPrimitiveData<Int32> data) { }

	public int Next(int number) { }

}

