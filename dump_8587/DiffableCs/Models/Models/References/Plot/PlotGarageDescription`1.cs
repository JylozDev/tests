namespace Models.References.Plot;

[BinarySerializable]
public class PlotGarageDescription
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <SpawnLootPoint>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<T, PlotGarageSlotDescription>> <SlotsLazy>k__BackingField; //Field offset: 0x0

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

	public IReadOnlyDictionary<T, PlotGarageSlotDescription> Slots
	{
		 get { } //Length: 42
	}

	public Lazy<IReadOnlyDictionary`2<T, PlotGarageSlotDescription>> SlotsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 SpawnLootPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public PlotGarageDescription`1(Vector3 position, Vector3 spawnLootPoint, Vector3 interactPoint, InteractDescription interactDescription, Lazy<IReadOnlyDictionary`2<T, PlotGarageSlotDescription>> slotsLazy) { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public IReadOnlyDictionary<T, PlotGarageSlotDescription> get_Slots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<T, PlotGarageSlotDescription>> get_SlotsLazy() { }

	[CompilerGenerated]
	public Vector3 get_SpawnLootPoint() { }

	public static PlotGarageDescription<T> New(Vector3 position, Vector3 spawnLootPoint, Vector3 interactPoint, InteractDescription interactDescription, IReadOnlyDictionary<T, PlotGarageSlotDescription> slots) { }

}

