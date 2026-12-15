namespace Models.References.FirstAidCabinet;

[BinarySerializable]
public class PlotFirstAidCabinetDescription
{
	[CompilerGenerated]
	private readonly Func<FirstAidCabinetSlotDescription> <SlotDescriptionFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly OrientedPoint <Position>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly OrientedPoint <PlayerSpawnPoint>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsBuiltIn>k__BackingField; //Field offset: 0x28

	public bool IsBuiltIn
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OrientedPoint PlayerSpawnPoint
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OrientedPoint Position
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FirstAidCabinetSlotDescription SlotDescription
	{
		 get { } //Length: 37
	}

	public Func<FirstAidCabinetSlotDescription> SlotDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotFirstAidCabinetDescription(Func<FirstAidCabinetSlotDescription> slotDescriptionFunc, OrientedPoint position, OrientedPoint playerSpawnPoint, bool isBuiltIn) { }

	[CompilerGenerated]
	public bool get_IsBuiltIn() { }

	[CompilerGenerated]
	public OrientedPoint get_PlayerSpawnPoint() { }

	[CompilerGenerated]
	public OrientedPoint get_Position() { }

	public FirstAidCabinetSlotDescription get_SlotDescription() { }

	[CompilerGenerated]
	public Func<FirstAidCabinetSlotDescription> get_SlotDescriptionFunc() { }

}

