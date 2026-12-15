namespace Tripolygon.UModelerX.Runtime;

public abstract class UMXModelerCommandBase : UMXCommand, ICommandPrefabModel
{
	[SerializeField]
	private UModelerXEditableMesh modelerMesh; //Field offset: 0x30
	[SerializeField]
	private int modelerMeshInstanceID; //Field offset: 0x38
	[SerializeField]
	private int sceneHandleIndex; //Field offset: 0x3C
	[SerializeField]
	public bool undoRedoSelectObject; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private SourceMesh <sourceMesh>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private EdMeshBackup edMeshBackup; //Field offset: 0x50

	public override EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	[Browsable(False)]
	public EdMeshBackup EdMeshBackup
	{
		 get { } //Length: 5
	}

	[ValidationNotNull]
	public UModelerXEditableMesh ModelerMesh
	{
		 get { } //Length: 187
		 set { } //Length: 210
	}

	protected override bool ModelerRequired
	{
		 get { } //Length: 3
	}

	public override UMXCommandModificationType ModificationType
	{
		 get { } //Length: 6
	}

	public SourceMesh sourceMesh
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected UMXModelerCommandBase() { }

	public override void BackupData() { }

	public override void EnqueueLateEdMeshBuilding() { }

	public override EdBuildHint get_BuildHint() { }

	public EdMeshBackup get_EdMeshBackup() { }

	public UModelerXEditableMesh get_ModelerMesh() { }

	protected override bool get_ModelerRequired() { }

	public override UMXCommandModificationType get_ModificationType() { }

	[CompilerGenerated]
	public SourceMesh get_sourceMesh() { }

	public override IUMXBuildObject GetBuildObject() { }

	protected override EdMesh GetEdMesh() { }

	public UModelerXEditableMesh GetModeler() { }

	protected EdElemSelection GetSelection() { }

	protected virtual void OnPostExecute(UMXCommandContext commandContext) { }

	internal virtual void OnPostUndo() { }

	protected virtual void OnPreExecute() { }

	protected virtual void OnPreUndo() { }

	private void PreUndoRedo() { }

	public override void RestoreData() { }

	public void set_ModelerMesh(UModelerXEditableMesh value) { }

	[CompilerGenerated]
	public void set_sourceMesh(SourceMesh value) { }

	private void SourceMeshBackup() { }

	private override int Tripolygon.UModelerX.Runtime.ICommandPrefabModel.GetSceneHandleIndex() { }

	public override bool Verify() { }

}

