namespace Tripolygon.UModelerX.Runtime;

public class UVFitBoundaryCommand : UVPositionCommand
{
	[CompilerGenerated]
	[SerializeField]
	private AABB <UVBoundary>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <SelectedFaceIDs>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private bool <UVFitFull>k__BackingField; //Field offset: 0xA0

	public Int32[] SelectedFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public AABB UVBoundary
	{
		[CompilerGenerated]
		 get { } //Length: 33
		[CompilerGenerated]
		 set { } //Length: 30
	}

	public bool UVFitFull
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private UVFitBoundaryCommand() { }

	public UVFitBoundaryCommand(UModelerXEditableMesh modelerMesh, AABB inUVBoundary, IEnumerable<Int32> inFaceIDs, int uvChannel, bool uvFitFull = false) { }

	[CompilerGenerated]
	private int <.ctor>b__16_0(int a) { }

	public static AABB[] CalculateCells(int count, float spacing) { }

	protected static void CalculateOptimalHorizontalCellCount(int total_cell_count, ref int xCount, ref int yCount) { }

	[CompilerGenerated]
	public Int32[] get_SelectedFaceIDs() { }

	[CompilerGenerated]
	public AABB get_UVBoundary() { }

	[CompilerGenerated]
	public bool get_UVFitFull() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_SelectedFaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_UVBoundary(AABB value) { }

	[CompilerGenerated]
	public void set_UVFitFull(bool value) { }

}

