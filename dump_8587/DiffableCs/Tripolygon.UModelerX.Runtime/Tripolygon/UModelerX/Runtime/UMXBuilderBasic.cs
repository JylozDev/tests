namespace Tripolygon.UModelerX.Runtime;

public class UMXBuilderBasic : UMXBuilder
{
	private BuildRendererableMeshCache rendererableMeshCache; //Field offset: 0x10

	public virtual EdBuildVersion RenderableMeshVersion
	{
		 get { } //Length: 51
	}

	public UMXBuilderBasic() { }

	public virtual void BuildVersionReset() { }

	public virtual EdBuildVersion get_RenderableMeshVersion() { }

	public virtual void WritePickingMesh(EdMesh edMesh, Mesh mesh) { }

	public virtual void WriteRenderableMesh(EdMesh edMesh, RenderableMesh renderableMesh) { }

	public virtual void WriteRenderableMeshOptimizer(EdMesh edMesh, RenderableMesh renderableMesh) { }

}

