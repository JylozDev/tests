namespace Tripolygon.UModelerX.Runtime;

public interface IElemPickerMethods
{

	public bool ApplyAnimation
	{
		 get { } //Length: 0
	}

	public List<Int32> OnlyEdges
	{
		 get { } //Length: 0
	}

	public List<Int32> OnlyVertices
	{
		 get { } //Length: 0
	}

	public bool get_ApplyAnimation() { }

	public List<Int32> get_OnlyEdges() { }

	public List<Int32> get_OnlyVertices() { }

	public EdBuildVersion GetBuildVersion() { }

	public ComputeMesh GetComputePickingMesh() { }

	public EdMesh GetEdMesh() { }

	public Mesh GetPickingMesh(EditorMeshIndex editorMeshIndex) { }

	public Transform GetTM() { }

}

