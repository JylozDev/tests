namespace Tripolygon.UModelerX.Runtime;

public class ElemUVSelectionCommand : ElemSelectionCommandCommon
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <UVIDs>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <Loops>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private SelectMode <SelectMode>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private int <UVChannel>k__BackingField; //Field offset: 0xBC

	public Int32[] Loops
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public SelectMode SelectMode
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int UVChannel
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Int32[] UVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	private ElemUVSelectionCommand() { }

	public ElemUVSelectionCommand(UModelerXEditableMesh modelerMesh, IEnumerable<Int32> inSelectedUVs = null, IEnumerable<Int32> inSelectedLoops = null, IEnumerable<Int32> inSelectedFaces = null, SelectMode inSelectMode = 0) { }

	[CompilerGenerated]
	public Int32[] get_Loops() { }

	[CompilerGenerated]
	public SelectMode get_SelectMode() { }

	[CompilerGenerated]
	public int get_UVChannel() { }

	[CompilerGenerated]
	public Int32[] get_UVIDs() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	private void Select() { }

	[CompilerGenerated]
	public void set_Loops(Int32[] value) { }

	[CompilerGenerated]
	public void set_SelectMode(SelectMode value) { }

	[CompilerGenerated]
	public void set_UVChannel(int value) { }

	[CompilerGenerated]
	public void set_UVIDs(Int32[] value) { }

}

