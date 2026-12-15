namespace Models.References.BuildingLoot;

[BinarySerializable]
public class BuildingLootConfig
{
	[CompilerGenerated]
	private readonly int <MaxCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <Lifetime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<BuilderLootDescription> <BuilderLootFunc>k__BackingField; //Field offset: 0x20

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

	public int MaxCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public BuildingLootConfig(int maxCount, long lifetime, Func<BuilderLootDescription> builderLootFunc) { }

	public BuilderLootDescription get_BuilderLoot() { }

	[CompilerGenerated]
	public Func<BuilderLootDescription> get_BuilderLootFunc() { }

	[CompilerGenerated]
	public long get_Lifetime() { }

	[CompilerGenerated]
	public int get_MaxCount() { }

}

