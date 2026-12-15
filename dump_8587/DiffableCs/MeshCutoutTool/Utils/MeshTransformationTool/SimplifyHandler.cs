namespace Utils.MeshTransformationTool;

internal class SimplifyHandler
{
	private SimplifyJob _simplifyJob; //Field offset: 0x10
	private readonly VertexAttributeDescriptor[] _attributes; //Field offset: 0x60

	public SimplifyHandler() { }

	private int BuildUVMask(VertexAttributeDescriptor[] descriptors) { }

	public Mesh FinishMesh(ref DelayedSimplifyJobContainer container) { }

	public void FinishProcess(ref DelayedSimplifyJobContainer container) { }

	internal JobHandle StartProcess(ref DelayedSimplifyJobContainer container) { }

}

