namespace Tripolygon.UModelerX.Runtime;

public class UVAlignmentCommand : UVPositionCommand
{
	internal enum UVAlignmentAxis : int
	{
		X = 0,
		Y = 1,
		Auto = 2,
	}

	internal enum UVAlignmentType : int
	{
		Min = 0,
		Center = 1,
		Max = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private bool <AdjacentCollapse>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private UVAlignmentAxis <AlignmentAxis>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	[SerializeField]
	private UVAlignmentType <AlignmentType>k__BackingField; //Field offset: 0x80

	public bool AdjacentCollapse
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public UVAlignmentAxis AlignmentAxis
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public UVAlignmentType AlignmentType
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private UVAlignmentCommand() { }

	public UVAlignmentCommand(UModelerXEditableMesh modelerMesh, bool inAdjacentCollapse, UVAlignmentAxis inAlignmentAxis, UVAlignmentType inAlignmentType) { }

	[CompilerGenerated]
	public bool get_AdjacentCollapse() { }

	[CompilerGenerated]
	public UVAlignmentAxis get_AlignmentAxis() { }

	[CompilerGenerated]
	public UVAlignmentType get_AlignmentType() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_AdjacentCollapse(bool value) { }

	[CompilerGenerated]
	public void set_AlignmentAxis(UVAlignmentAxis value) { }

	[CompilerGenerated]
	public void set_AlignmentType(UVAlignmentType value) { }

}

