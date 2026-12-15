namespace Tripolygon.UModelerX.Runtime;

public class ElemSelectionCommand : ElemSelectionCommandCommon
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <VertexIDs>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <EdgeIDs>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <VertexGroupIDs>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <EdgeGroupIDs>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceGroupIDs>k__BackingField; //Field offset: 0xD0

	public Int32[] EdgeGroupIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] EdgeIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] FaceGroupIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] VertexGroupIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] VertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public ElemSelectionCommand(RenderableElemIDs inSelectedElems) { }

	public ElemSelectionCommand() { }

	[CompilerGenerated]
	public Int32[] get_EdgeGroupIDs() { }

	[CompilerGenerated]
	public Int32[] get_EdgeIDs() { }

	[CompilerGenerated]
	public Int32[] get_FaceGroupIDs() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_VertexGroupIDs() { }

	[CompilerGenerated]
	public Int32[] get_VertexIDs() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	private void Select() { }

	private void SelectEdges(Int32[] edgeIDs) { }

	private void SelectFaces(Int32[] faceIDs) { }

	private void SelectVertices(Int32[] vertexIDs) { }

	[CompilerGenerated]
	public void set_EdgeGroupIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_EdgeIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_FaceGroupIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_VertexGroupIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_VertexIDs(Int32[] value) { }

}

