namespace Tripolygon.UModelerX.Runtime;

public class LinearArrayPickingMesh : IElemPickerMethods
{
	[SerializeField]
	private EdMesh mesh; //Field offset: 0x10
	[SerializeField]
	private LinearArrayModifier arrayModifier; //Field offset: 0x18
	private EditorMeshes editorMeshes; //Field offset: 0x20
	[SerializeField]
	private UModelerXEditableMesh modeler; //Field offset: 0x28
	public EdElemSelection edElemSelection; //Field offset: 0x30

	public override List<Int32> OnlyEdges
	{
		 get { } //Length: 49
	}

	public override List<Int32> OnlyVertices
	{
		 get { } //Length: 49
	}

	private override bool Tripolygon.UModelerX.Runtime.IElemPickerMethods.ApplyAnimation
	{
		private get { } //Length: 3
	}

	public LinearArrayPickingMesh() { }

	public void Build() { }

	public void CopyPoint(ref Vector3 point) { }

	public override List<Int32> get_OnlyEdges() { }

	public override List<Int32> get_OnlyVertices() { }

	public override EdBuildVersion GetBuildVersion() { }

	public EditorMeshes GetEditorMeshes() { }

	public override EdMesh GetEdMesh() { }

	public override Mesh GetPickingMesh(EditorMeshIndex editorMeshIndex) { }

	public Vector3 GetPos(int vertexID) { }

	public override Transform GetTM() { }

	public void Init(LinearArrayModifier modifier) { }

	public void InitOverlay() { }

	public void Invalidate() { }

	public void Render(EdElemSelection edElemSelection) { }

	public void SetModifier(LinearArrayModifier modifier) { }

	private override bool Tripolygon.UModelerX.Runtime.IElemPickerMethods.get_ApplyAnimation() { }

	private override ComputeMesh Tripolygon.UModelerX.Runtime.IElemPickerMethods.GetComputePickingMesh() { }

	public void UpdatePosition(Vector3 position) { }

	public void UpdateSelection(EdElemSelection selection) { }

}

