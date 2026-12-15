namespace Models.References.Plot;

public class LocationGarageDescription
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <SpawnLootPoint>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<T, LocationVehicleSlotDescription`1<T>> <Slots>k__BackingField; //Field offset: 0x0

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public IReadOnlyDictionary<T, LocationVehicleSlotDescription`1<T>> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 SpawnLootPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationGarageDescription`1(int entityId, Vector3 position, Vector3 spawnLootPoint, Vector3 interactPoint, InteractDescription interactDescription, IReadOnlyDictionary<T, LocationVehicleSlotDescription`1<T>> slots) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<T, LocationVehicleSlotDescription`1<T>> get_Slots() { }

	[CompilerGenerated]
	public Vector3 get_SpawnLootPoint() { }

}

