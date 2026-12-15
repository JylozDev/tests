namespace Tripolygon.UModelerX.Runtime;

public class FFDCageMesh : IElemPickerMethods
{
	[SerializeField]
	private UModelerXEditableMesh modeler; //Field offset: 0x10
	[SerializeField]
	private EdMesh mesh; //Field offset: 0x18
	[SerializeField]
	private FFDModifier ffdModifier; //Field offset: 0x20
	private EditorMeshes editorMeshes; //Field offset: 0x28
	public EdElemSelection edElemSelection; //Field offset: 0x30

	public override List<Int32> OnlyEdges
	{
		 get { } //Length: 44
	}

	public override List<Int32> OnlyVertices
	{
		 get { } //Length: 44
	}

	private override bool Tripolygon.UModelerX.Runtime.IElemPickerMethods.ApplyAnimation
	{
		private get { } //Length: 3
	}

	public FFDCageMesh() { }

	public void Build() { }

	public void CopyControlPoints(ref Vector3[] destPoints) { }

	public override List<Int32> get_OnlyEdges() { }

	public override List<Int32> get_OnlyVertices() { }

	public override EdBuildVersion GetBuildVersion() { }

	public EditorMeshes GetEditorMeshes() { }

	public override EdMesh GetEdMesh() { }

	public override Mesh GetPickingMesh(EditorMeshIndex editorMeshIndex) { }

	public override Transform GetTM() { }

	public void Init(Vector3[] points, int segment, FFDModifier modifier) { }

	public void InitOverlay() { }

	public void Invalidate() { }

	public void OnDuplicate(FFDModifier modifier, FFDCageMesh sourceCageMesh) { }

	public void Render(EdElemSelection edElemSelection, IHandles handles) { }

	public void SetModifier(FFDModifier modifier) { }

	private override bool Tripolygon.UModelerX.Runtime.IElemPickerMethods.get_ApplyAnimation() { }

	private override ComputeMesh Tripolygon.UModelerX.Runtime.IElemPickerMethods.GetComputePickingMesh() { }

	public void UpdateSelection(EdElemSelection selection) { }

}

