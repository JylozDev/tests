namespace Utils.MeshTransformationTool;

internal struct DelayedCutoutJobContainer
{
	public TaskCompletionSource<MeshResult> TaskSource; //Field offset: 0x0
	public CancellationToken CancellationToken; //Field offset: 0x8
	public bool JobIsQueued; //Field offset: 0x10
	public Mesh OriginalMesh; //Field offset: 0x18
	public Obb[] Obbs; //Field offset: 0x20
	public MeshDataArray SourceArray; //Field offset: 0x28
	public MeshDataArray DestinationArray; //Field offset: 0x38
	public Mesh WorkMesh; //Field offset: 0x48

	public void Clear() { }

}

