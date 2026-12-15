namespace Tripolygon.UModelerX.Runtime;

public class ShellModifierCache
{
	public float outerAmount; //Field offset: 0x10
	public float innerAmount; //Field offset: 0x14
	public int segments; //Field offset: 0x18
	public bool evenThickness; //Field offset: 0x1C
	public int borderCount; //Field offset: 0x20
	public EdMesh edMesh; //Field offset: 0x28
	internal ShellVertex[] shellVertices; //Field offset: 0x30
	public EditorMeshes editorMeshes; //Field offset: 0x38

	public ShellModifierCache() { }

	public void Build(EdMesh shellMesh) { }

	public void Destroy() { }

	protected virtual void Finalize() { }

}

