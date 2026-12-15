namespace Tripolygon.UModelerX.Runtime;

public class UVMoveToCommand : UVPositionCommand
{
	internal enum UVMoveTarget : int
	{
		First = 0,
		Last = 1,
		Center = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private bool <AdjacentCollapse>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private UVMoveTarget <AlignmentType>k__BackingField; //Field offset: 0x7C

	public bool AdjacentCollapse
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public UVMoveTarget AlignmentType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private UVMoveToCommand() { }

	public UVMoveToCommand(UModelerXEditableMesh modelerMesh, IEnumerable<Int32> inUVIDs, UVMoveTarget inAlignmentType) { }

	[CompilerGenerated]
	public bool get_AdjacentCollapse() { }

	[CompilerGenerated]
	public UVMoveTarget get_AlignmentType() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_AdjacentCollapse(bool value) { }

	[CompilerGenerated]
	public void set_AlignmentType(UVMoveTarget value) { }

}

