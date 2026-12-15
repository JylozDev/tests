namespace Tripolygon.UModelerX.Runtime;

public class UVSpaceCommand : UVPositionCommand
{
	internal enum UVSpaceAxis : int
	{
		X = 0,
		Y = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private UVSpaceAxis <AlignmentAxis>k__BackingField; //Field offset: 0x78

	public UVSpaceAxis AlignmentAxis
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private UVSpaceCommand() { }

	public UVSpaceCommand(UModelerXEditableMesh modelerMesh, List<Int32> inUVIDs, UVSpaceAxis inAlignmentAxis) { }

	[CompilerGenerated]
	private int <OnExecute>b__0_0(int a, int b) { }

	[CompilerGenerated]
	private int <OnExecute>b__0_1(int a, int b) { }

	[CompilerGenerated]
	public UVSpaceAxis get_AlignmentAxis() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_AlignmentAxis(UVSpaceAxis value) { }

}

