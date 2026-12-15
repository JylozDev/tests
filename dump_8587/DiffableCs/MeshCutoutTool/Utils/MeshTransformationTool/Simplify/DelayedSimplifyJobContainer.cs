namespace Utils.MeshTransformationTool.Simplify;

internal struct DelayedSimplifyJobContainer
{
	public TaskCompletionSource<MeshResult> TaskSource; //Field offset: 0x0
	public CancellationToken CancellationToken; //Field offset: 0x8
	public bool JobIsQueued; //Field offset: 0x10
	public float Quality; //Field offset: 0x14
	public Mesh OriginalMesh; //Field offset: 0x18
	public Mesh WorkMesh; //Field offset: 0x20
	public SimplificationOptions SimplificationOptions; //Field offset: 0x28
	public MeshDataArray SourceArray; //Field offset: 0x50
	public MeshDataArray DestinationArray; //Field offset: 0x60

	public void Clear() { }

}

