namespace Models.Models.LocationDoor;

public class LocationDoorModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationDoorInitializeModel <Initialize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LocationDoorDestroyModel <Destroy>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<UnlockStateDescription> <UnlockState>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly LocationDoorDescription <Description>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly DoorModel <DoorModel>k__BackingField; //Field offset: 0x38

	public LocationDoorDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationDoorDestroyModel Destroy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DoorModel DoorModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public LocationDoorInitializeModel Initialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<UnlockStateDescription> UnlockState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationDoorModel(int id, LocationDoorDescription locationDoorDescription, LocationDoorData data) { }

	[CompilerGenerated]
	public LocationDoorDescription get_Description() { }

	[CompilerGenerated]
	public LocationDoorDestroyModel get_Destroy() { }

	[CompilerGenerated]
	public DoorModel get_DoorModel() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public LocationDoorInitializeModel get_Initialize() { }

	[CompilerGenerated]
	public IPrimitiveModel<UnlockStateDescription> get_UnlockState() { }

}

