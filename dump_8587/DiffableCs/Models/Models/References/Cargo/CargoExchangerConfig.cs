namespace Models.References.Cargo;

[BinarySerializable]
public class CargoExchangerConfig
{
	[CompilerGenerated]
	private readonly int <MaxCashAmount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxCargoAmount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <MaxPutCargoQueueLength>k__BackingField; //Field offset: 0x18

	public int MaxCargoAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxCashAmount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int MaxPutCargoQueueLength
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CargoExchangerConfig(int maxCashAmount, int maxCargoAmount, int maxPutCargoQueueLength) { }

	[CompilerGenerated]
	public int get_MaxCargoAmount() { }

	[CompilerGenerated]
	public int get_MaxCashAmount() { }

	[CompilerGenerated]
	public int get_MaxPutCargoQueueLength() { }

}

