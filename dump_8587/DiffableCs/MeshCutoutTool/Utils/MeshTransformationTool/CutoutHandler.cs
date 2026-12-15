namespace Utils.MeshTransformationTool;

internal class CutoutHandler
{
	private CutoutJob _cutoutJob; //Field offset: 0x10
	private readonly VertexAttributeDescriptor[] _vertexAttributeDescriptors; //Field offset: 0x48

	public CutoutHandler() { }

	public Mesh FinishMesh(ref DelayedCutoutJobContainer container) { }

	public void FinishProcess(ref DelayedCutoutJobContainer container) { }

	public JobHandle StartProcess(ref DelayedCutoutJobContainer container) { }

}

