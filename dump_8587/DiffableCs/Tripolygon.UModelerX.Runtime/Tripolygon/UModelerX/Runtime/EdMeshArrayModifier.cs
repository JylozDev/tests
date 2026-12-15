namespace Tripolygon.UModelerX.Runtime;

public abstract class EdMeshArrayModifier : OperatorModifier
{
	internal enum ELengthType : int
	{
		Total = 0,
		Interval = 1,
	}

	[SerializeField]
	private LinearArrayPickingMesh pickingMesh; //Field offset: 0xD8
	[CompilerGenerated]
	private ArraySelection <ArraySelection>k__BackingField; //Field offset: 0xE0

	public ArraySelection ArraySelection
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public LinearArrayPickingMesh PickingMesh
	{
		 get { } //Length: 8
	}

	protected EdMeshArrayModifier() { }

	protected virtual void AdditionalCheck(ref EdBuildHint hint) { }

	[CompilerGenerated]
	public ArraySelection get_ArraySelection() { }

	public LinearArrayPickingMesh get_PickingMesh() { }

	public virtual EditorMeshes GetEditorMeshes() { }

	public EdMesh GetPickingMesh() { }

	public virtual EdElemSelection GetSelection() { }

	protected void InitSelectionHighlight() { }

	protected virtual void OnAfterDeserialize() { }

	protected virtual void OnEnter() { }

	protected virtual void OnInitialize() { }

	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e) { }

	[CompilerGenerated]
	public void set_ArraySelection(ArraySelection value) { }

}

