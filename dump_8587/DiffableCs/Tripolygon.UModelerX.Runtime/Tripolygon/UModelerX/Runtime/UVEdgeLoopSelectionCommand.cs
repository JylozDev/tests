namespace Tripolygon.UModelerX.Runtime;

public class UVEdgeLoopSelectionCommand : UVEditorCompositeCommand, IUMXCommandUndoLabel
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <Loops>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private SelectMode <SelectMode>k__BackingField; //Field offset: 0x68
	[SerializeField]
	public int UVChannel; //Field offset: 0x6C

	public Int32[] Loops
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SelectMode SelectMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private override string Tripolygon.UModelerX.Runtime.IUMXCommandUndoLabel.UndoRedoLabel
	{
		private get { } //Length: 44
	}

	public UVEdgeLoopSelectionCommand() { }

	public UVEdgeLoopSelectionCommand(UModelerXEditableMesh modelerMesh, IEnumerable<Int32> inSelectedLoops = null, SelectMode inSelectMode = 1) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public Int32[] get_Loops() { }

	[CompilerGenerated]
	public SelectMode get_SelectMode() { }

	private void SelectDirection(int loopID, ref HashSet<Int32>& loopHash) { }

	[CompilerGenerated]
	public void set_Loops(Int32[] value) { }

	[CompilerGenerated]
	public void set_SelectMode(SelectMode value) { }

	private override string Tripolygon.UModelerX.Runtime.IUMXCommandUndoLabel.get_UndoRedoLabel() { }

}

