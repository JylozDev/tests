namespace Tripolygon.UModelerX.Runtime;

public class UVFaceUnwrapCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	private List<Int32> clearFaceIDs; //Field offset: 0x68
	private List<Vector2> unwrappedUVs; //Field offset: 0x70
	private List<Int32> unwrappedNewUVIDs; //Field offset: 0x78
	private List<Int32> unwrappedNewsVertexIDs; //Field offset: 0x80
	private List<Int32> unwrappedLoopIDs; //Field offset: 0x88
	private List<Int32> unwrappedUVIDs; //Field offset: 0x90
	private List<Int32> unwrappedUVsVertexIDs; //Field offset: 0x98
	[SerializeField]
	public int UVChannel; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <SelectedFaceIDs>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private bool <Individual>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private bool <Cancel>k__BackingField; //Field offset: 0xB1
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <LoopIDs>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <UnwrappedUVIDs>k__BackingField; //Field offset: 0xC0

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public bool Cancel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool Individual
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Int32[] LoopIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] SelectedFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public private Int32[] UnwrappedUVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public UVFaceUnwrapCommand(UModelerXEditableMesh modelerMesh, IEnumerable<Int32> inSelectedFaceIDs, int uvChannel, bool inIndividual, bool unwrapCancel) { }

	public UVFaceUnwrapCommand(UModelerXEditableMesh modelerMesh, IEnumerable<Int32> inSelectedFaceIDs, int uvChannel, bool inIndividual) { }

	public UVFaceUnwrapCommand(UModelerXEditableMesh modelerMesh, IEnumerable<Int32> inSelectedFaceIDs, bool inIndividual) { }

	public UVFaceUnwrapCommand(UModelerXEditableMesh modelerMesh, IEnumerable<Int32> inSelectedFaceIDs) { }

	private UVFaceUnwrapCommand() { }

	private void CollectiveUnwrap() { }

	private void CreateUnwrapUVs() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public bool get_Cancel() { }

	[CompilerGenerated]
	public bool get_Individual() { }

	[CompilerGenerated]
	public Int32[] get_LoopIDs() { }

	[CompilerGenerated]
	public Int32[] get_SelectedFaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_UnwrappedUVIDs() { }

	private int GetNewUVID(int uvData) { }

	private int GetNewUVIndex() { }

	private void IndividualUnwrap() { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_Cancel(bool value) { }

	[CompilerGenerated]
	public void set_Individual(bool value) { }

	[CompilerGenerated]
	public void set_LoopIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_SelectedFaceIDs(Int32[] value) { }

	[CompilerGenerated]
	private void set_UnwrappedUVIDs(Int32[] value) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

	protected void UpdateUnwraps() { }

	private void UVClear() { }

}

