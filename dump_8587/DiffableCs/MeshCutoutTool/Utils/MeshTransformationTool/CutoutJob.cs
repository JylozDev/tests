namespace Utils.MeshTransformationTool;

[BurstCompile]
internal struct CutoutJob : IJob
{
	[ReadOnly]
	public NativeArray<Obb> Obbs; //Field offset: 0x0
	[ReadOnly]
	public MeshData Source; //Field offset: 0x10
	[ReadOnly]
	public NativeArray<VertexAttributeDescriptor> Attributes; //Field offset: 0x18
	public MeshData Destination; //Field offset: 0x28
	private int _sourceVertexCount; //Field offset: 0x30
	private int _sourceIndexCount; //Field offset: 0x34

	public override void Execute() { }

}

