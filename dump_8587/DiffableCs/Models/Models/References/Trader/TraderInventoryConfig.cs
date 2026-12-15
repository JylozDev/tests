namespace Models.References.Trader;

[BinarySerializable]
public class TraderInventoryConfig
{
	[CompilerGenerated]
	private readonly Func<TraderInventoryDescription> <LaptopFunc>k__BackingField; //Field offset: 0x10

	public TraderInventoryDescription Laptop
	{
		 get { } //Length: 37
	}

	public Func<TraderInventoryDescription> LaptopFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TraderInventoryConfig(Func<TraderInventoryDescription> laptopFunc) { }

	public TraderInventoryDescription get_Laptop() { }

	[CompilerGenerated]
	public Func<TraderInventoryDescription> get_LaptopFunc() { }

}

