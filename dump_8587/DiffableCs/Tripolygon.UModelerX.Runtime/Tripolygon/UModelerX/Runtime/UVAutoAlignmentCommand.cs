namespace Tripolygon.UModelerX.Runtime;

public class UVAutoAlignmentCommand : UVPositionCommand
{
	[CompilerGenerated]
	[SerializeField]
	private bool <NotBreakFace>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private bool <AdjacentCollapse>k__BackingField; //Field offset: 0x79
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

	public bool NotBreakFace
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private UVAutoAlignmentCommand() { }

	public UVAutoAlignmentCommand(UModelerXEditableMesh modelerMesh, int uvChannel, bool inAdjacentCollapse, bool inNotBreakFace, UVAlignmentAxis inAlignmentAxis, UVAlignmentType inAlignmentType) { }

	[CompilerGenerated]
	public bool get_AdjacentCollapse() { }

	[CompilerGenerated]
	public UVAlignmentAxis get_AlignmentAxis() { }

	[CompilerGenerated]
	public UVAlignmentType get_AlignmentType() { }

	[CompilerGenerated]
	public bool get_NotBreakFace() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_AdjacentCollapse(bool value) { }

	[CompilerGenerated]
	public void set_AlignmentAxis(UVAlignmentAxis value) { }

	[CompilerGenerated]
	public void set_AlignmentType(UVAlignmentType value) { }

	[CompilerGenerated]
	public void set_NotBreakFace(bool value) { }

}

