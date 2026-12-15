namespace Tripolygon.UModelerX.Runtime;

public class UVCubeUnwrapCommand : UVPositionCommand, IUMXCommandUndoLabel
{
	internal enum ProjectionAxis : int
	{
		Normal = 0,
		View = 1,
		X = 2,
		Y = 3,
		Z = 4,
	}

	[CompilerGenerated]
	[SerializeField]
	private Int32[] <SelectedFaceIDs>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private ProjectionAxis <Axis>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private bool <Individual>k__BackingField; //Field offset: 0x84

	public ProjectionAxis Axis
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool Individual
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Int32[] SelectedFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private override string Tripolygon.UModelerX.Runtime.IUMXCommandUndoLabel.UndoRedoLabel
	{
		private get { } //Length: 44
	}

	private UVCubeUnwrapCommand() { }

	public UVCubeUnwrapCommand(UModelerXEditableMesh modelerMesh, ProjectionAxis inAxis, bool inIndividual) { }

	[CompilerGenerated]
	private int <.ctor>b__17_0(int a) { }

	[CompilerGenerated]
	public ProjectionAxis get_Axis() { }

	[CompilerGenerated]
	public bool get_Individual() { }

	[CompilerGenerated]
	public Int32[] get_SelectedFaceIDs() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_Axis(ProjectionAxis value) { }

	[CompilerGenerated]
	public void set_Individual(bool value) { }

	[CompilerGenerated]
	public void set_SelectedFaceIDs(Int32[] value) { }

	private override string Tripolygon.UModelerX.Runtime.IUMXCommandUndoLabel.get_UndoRedoLabel() { }

}

