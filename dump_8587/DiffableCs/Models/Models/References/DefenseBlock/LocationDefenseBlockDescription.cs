namespace Models.References.DefenseBlock;

[BinarySerializable]
public class LocationDefenseBlockDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public DefenseBlockDescription description; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal DefenseBlockDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly DefenseBlockEntityIds <EntityIds>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<DefenseBlockDescription> <DescriptionFunc>k__BackingField; //Field offset: 0x40

	public DefenseBlockDescription Description
	{
		 get { } //Length: 37
	}

	public Func<DefenseBlockDescription> DescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockEntityIds EntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationDefenseBlockDescription(string id, int index, DefenseBlockEntityIds entityIds, Vector3 position, InteractDescription interactDescription, Func<DefenseBlockDescription> descriptionFunc) { }

	public DefenseBlockDescription get_Description() { }

	[CompilerGenerated]
	public Func<DefenseBlockDescription> get_DescriptionFunc() { }

	[CompilerGenerated]
	public DefenseBlockEntityIds get_EntityIds() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public static LocationDefenseBlockDescription New(string id, int index, DefenseBlockEntityIds entityIds, Vector3 position, InteractDescription interactDescription, DefenseBlockDescription description) { }

}

