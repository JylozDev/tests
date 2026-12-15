namespace Tripolygon.UModelerX.Runtime;

public abstract class UMXBuilder
{

	public abstract EdBuildVersion RenderableMeshVersion
	{
		 get { } //Length: 0
	}

	protected UMXBuilder() { }

	public abstract void BuildVersionReset() { }

	public abstract EdBuildVersion get_RenderableMeshVersion() { }

	public abstract void WritePickingMesh(EdMesh edMesh, Mesh mesh) { }

	public abstract void WriteRenderableMesh(EdMesh edMesh, RenderableMesh renderableMesh) { }

	public abstract void WriteRenderableMeshOptimizer(EdMesh edMesh, RenderableMesh renderableMesh) { }

}

