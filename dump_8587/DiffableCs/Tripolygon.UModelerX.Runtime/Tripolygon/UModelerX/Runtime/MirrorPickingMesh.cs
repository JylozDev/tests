namespace Tripolygon.UModelerX.Runtime;

public class MirrorPickingMesh : IElemPickerMethods
{
	[SerializeField]
	private EdMesh mesh; //Field offset: 0x10
	private EditorMeshes editorMeshes; //Field offset: 0x18
	[SerializeField]
	private UModelerXEditableMesh modeler; //Field offset: 0x20
	private EdElemSelection edElemSelection; //Field offset: 0x28

	public override List<Int32> OnlyEdges
	{
		 get { } //Length: 42
	}

	public override List<Int32> OnlyVertices
	{
		 get { } //Length: 42
	}

	private override bool Tripolygon.UModelerX.Runtime.IElemPickerMethods.ApplyAnimation
	{
		private get { } //Length: 3
	}

	public MirrorPickingMesh() { }

	public override List<Int32> get_OnlyEdges() { }

	public override List<Int32> get_OnlyVertices() { }

	public override EdBuildVersion GetBuildVersion() { }

	public EditorMeshes GetEditorMeshes() { }

	public override EdMesh GetEdMesh() { }

	public UModelerXEditableMesh GetModeler() { }

	public override Mesh GetPickingMesh(EditorMeshIndex editorMeshIndex) { }

	public override Transform GetTM() { }

	public void Render(EdElemSelection edElemSelection) { }

	public void SetEdMesh(UMXModifier modifier, EdMesh sourceMesh, EdElemSelection edElemSelection) { }

	public void SetModifier(UMXModifier modifier) { }

	private override bool Tripolygon.UModelerX.Runtime.IElemPickerMethods.get_ApplyAnimation() { }

	private override ComputeMesh Tripolygon.UModelerX.Runtime.IElemPickerMethods.GetComputePickingMesh() { }

}

