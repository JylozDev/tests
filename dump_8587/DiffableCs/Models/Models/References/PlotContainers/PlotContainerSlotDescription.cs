namespace Models.References.PlotContainers;

[BinarySerializable]
public class PlotContainerSlotDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public PlotContainerContextDescription container; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal PlotContainerContextDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly Func<PlotContainerContextDescription> <ContainerFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x24

	public PlotContainerContextDescription Container
	{
		 get { } //Length: 37
	}

	public Func<PlotContainerContextDescription> ContainerFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public PlotContainerSlotDescription(Func<PlotContainerContextDescription> containerFunc, Vector3 position, Quaternion orientation) { }

	public PlotContainerContextDescription get_Container() { }

	[CompilerGenerated]
	public Func<PlotContainerContextDescription> get_ContainerFunc() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public static PlotContainerSlotDescription New(PlotContainerContextDescription container, Vector3 position, Quaternion orientation) { }

}

