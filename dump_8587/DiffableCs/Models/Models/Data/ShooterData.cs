namespace Models.Data;

public class ShooterData : CompositeData
{
	[CompilerGenerated]
	private readonly MapVisibleEntitiesData <VisibleRobbers>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsSafeDoorUnlockInProcess>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsSafeDoorUnlocked>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly SetData<LocationBuildingDescription> <HighlightedBuildings>k__BackingField; //Field offset: 0x38

	public SetData<LocationBuildingDescription> HighlightedBuildings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsSafeDoorUnlocked
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsSafeDoorUnlockInProcess
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MapVisibleEntitiesData VisibleRobbers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ShooterData(ReadOnlyEnum<BattleCharacterSlotDescription> characterSlots, LocationBoundsModel locationBoundsModel, ReadOnlyEnum<LocationBuildingDescription> buildings) { }

	[CompilerGenerated]
	public SetData<LocationBuildingDescription> get_HighlightedBuildings() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsSafeDoorUnlocked() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsSafeDoorUnlockInProcess() { }

	[CompilerGenerated]
	public MapVisibleEntitiesData get_VisibleRobbers() { }

}

