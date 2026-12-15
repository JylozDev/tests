namespace Models.References.Water;

[BinarySerializable]
public class WaterZoneEntityDescription
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly WaterZoneDescription <Description>k__BackingField; //Field offset: 0x18

	public WaterZoneDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public WaterZoneEntityDescription(int entityId, WaterZoneDescription description) { }

	[CompilerGenerated]
	public WaterZoneDescription get_Description() { }

	[CompilerGenerated]
	public int get_EntityId() { }

}

