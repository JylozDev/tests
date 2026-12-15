namespace Tripolygon.UModelerX.Runtime;

public class ExtrudeCommand : DetachCommand
{
	public List<Int32> KillVertices; //Field offset: 0xD8
	public HashSet<Int32> KillOnlyEdges; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <OriginalOuterEdgeVertexIDs>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private List<Int32> <OriginalOuterEdgeUVIDs>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private List<Int32> <OriginalInnerLoopEdgeVertexIDs>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private List<Int32> <OriginalInnerLoopEdgeUVIDs>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private List<Int32> <OriginalOuterEdgeFaceIDs>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private List<Int32> <OriginalInnerLoopEdgeFaceIDs>k__BackingField; //Field offset: 0x110

	public List<Int32> OriginalInnerLoopEdgeFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> OriginalInnerLoopEdgeUVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> OriginalInnerLoopEdgeVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> OriginalOuterEdgeFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> OriginalOuterEdgeUVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> OriginalOuterEdgeVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public ExtrudeCommand() { }

	protected virtual void CreateElement() { }

	[CompilerGenerated]
	public List<Int32> get_OriginalInnerLoopEdgeFaceIDs() { }

	[CompilerGenerated]
	public List<Int32> get_OriginalInnerLoopEdgeUVIDs() { }

	[CompilerGenerated]
	public List<Int32> get_OriginalInnerLoopEdgeVertexIDs() { }

	[CompilerGenerated]
	public List<Int32> get_OriginalOuterEdgeFaceIDs() { }

	[CompilerGenerated]
	public List<Int32> get_OriginalOuterEdgeUVIDs() { }

	[CompilerGenerated]
	public List<Int32> get_OriginalOuterEdgeVertexIDs() { }

	protected virtual void InitailizeShelf() { }

	protected virtual void KillElement() { }

	[CompilerGenerated]
	public void set_OriginalInnerLoopEdgeFaceIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_OriginalInnerLoopEdgeUVIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_OriginalInnerLoopEdgeVertexIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_OriginalOuterEdgeFaceIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_OriginalOuterEdgeUVIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_OriginalOuterEdgeVertexIDs(List<Int32> value) { }

}

