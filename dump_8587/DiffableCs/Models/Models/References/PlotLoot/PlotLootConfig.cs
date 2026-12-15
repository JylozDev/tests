namespace Models.References.PlotLoot;

[BinarySerializable]
public class PlotLootConfig
{
	[CompilerGenerated]
	private readonly long <Lifetime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<BuilderLootDescription> <BuilderLootFunc>k__BackingField; //Field offset: 0x18

	public BuilderLootDescription BuilderLoot
	{
		 get { } //Length: 37
	}

	public Func<BuilderLootDescription> BuilderLootFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long Lifetime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotLootConfig(long lifetime, Func<BuilderLootDescription> builderLootFunc) { }

	public BuilderLootDescription get_BuilderLoot() { }

	[CompilerGenerated]
	public Func<BuilderLootDescription> get_BuilderLootFunc() { }

	[CompilerGenerated]
	public long get_Lifetime() { }

}

