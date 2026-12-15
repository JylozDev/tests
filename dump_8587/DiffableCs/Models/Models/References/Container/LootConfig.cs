namespace Models.References.Container;

[BinarySerializable]
public class LootConfig
{
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <CharacterLootRemoveDelay>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <MaxCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <Height>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <Gravity>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <AirResistance>k__BackingField; //Field offset: 0x2C

	public float AirResistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long CharacterLootRemoveDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float Gravity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Height
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public LootConfig(InteractDescription interactDescription, long characterLootRemoveDelay, int maxCount, float height, float gravity, float airResistance) { }

	[CompilerGenerated]
	public float get_AirResistance() { }

	[CompilerGenerated]
	public long get_CharacterLootRemoveDelay() { }

	[CompilerGenerated]
	public float get_Gravity() { }

	[CompilerGenerated]
	public float get_Height() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public int get_MaxCount() { }

}

