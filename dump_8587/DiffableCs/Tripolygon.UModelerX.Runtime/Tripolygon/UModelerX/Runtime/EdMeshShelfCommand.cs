namespace Tripolygon.UModelerX.Runtime;

public class EdMeshShelfCommand : UMXModelerCommandBase
{
	public static EdMeshShelf LastShelf; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private EdMeshShelf <edMeshShelf>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private EdMeshShelfCommand <edMeshAfterShelfCommand>k__BackingField; //Field offset: 0x60

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 66
	}

	public EdMeshShelfCommand edMeshAfterShelfCommand
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public EdMeshShelf edMeshShelf
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public EdMeshShelfCommand() { }

	protected void ExecuteAfterShelf() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public EdMeshShelfCommand get_edMeshAfterShelfCommand() { }

	[CompilerGenerated]
	public EdMeshShelf get_edMeshShelf() { }

	protected EdMeshShelf GetShelf() { }

	public ShelfStage GetShelfStageClear() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public virtual void RestoreData() { }

	[CompilerGenerated]
	public void set_edMeshAfterShelfCommand(EdMeshShelfCommand value) { }

	[CompilerGenerated]
	public void set_edMeshShelf(EdMeshShelf value) { }

	public void SetAfterShelfCommand(EdMeshShelfCommand edMeshAfterShelfCommand) { }

	protected override void SetShelfStageClear(ShelfStage shelfStage) { }

	protected void StageClearAfterShelf() { }

	public void UpdateMesh() { }

}

