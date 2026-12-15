namespace Models.References.WindowBlinds;

[BinarySerializable]
public class MainBuildingWindowBlindsAffectionDescription
{
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<MainBuildingDoorSlotDescription>> <DoorsLazy>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <StaticColliders>k__BackingField; //Field offset: 0x18

	public IReadOnlyList<MainBuildingDoorSlotDescription> Doors
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<MainBuildingDoorSlotDescription>> DoorsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int32> StaticColliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MainBuildingWindowBlindsAffectionDescription(Lazy<IReadOnlyList`1<MainBuildingDoorSlotDescription>> doorsLazy, IReadOnlyList<Int32> staticColliders) { }

	public IReadOnlyList<MainBuildingDoorSlotDescription> get_Doors() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<MainBuildingDoorSlotDescription>> get_DoorsLazy() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_StaticColliders() { }

	public static MainBuildingWindowBlindsAffectionDescription New(IReadOnlyList<MainBuildingDoorSlotDescription> doors, IReadOnlyList<Int32> staticColliders) { }

}

