namespace Models.References.Plot;

[BinarySerializable]
public class PlotMoneyWorkbenchDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public MoneyWorkbenchDescription description; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal MoneyWorkbenchDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly Func<MoneyWorkbenchDescription> <DescriptionFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x40

	public MoneyWorkbenchDescription Description
	{
		 get { } //Length: 37
	}

	public Func<MoneyWorkbenchDescription> DescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public PlotMoneyWorkbenchDescription(Func<MoneyWorkbenchDescription> descriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription) { }

	public MoneyWorkbenchDescription get_Description() { }

	[CompilerGenerated]
	public Func<MoneyWorkbenchDescription> get_DescriptionFunc() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public static PlotMoneyWorkbenchDescription New(MoneyWorkbenchDescription description, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription) { }

}

