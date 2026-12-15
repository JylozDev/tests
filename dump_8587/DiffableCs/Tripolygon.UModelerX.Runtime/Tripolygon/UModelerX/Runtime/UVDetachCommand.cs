namespace Tripolygon.UModelerX.Runtime;

public class UVDetachCommand : UVEditorCompositeCommand
{
	[SerializeField]
	private List<Int32> faceUpdateBackup; //Field offset: 0x60
	[SerializeField]
	public int UVChannel; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <LoopIDs>k__BackingField; //Field offset: 0x70

	public Int32[] LoopIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private UVDetachCommand() { }

	public UVDetachCommand(UModelerXEditableMesh modelerMesh, IEnumerable<Int32> inLoopIDs) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public Int32[] get_LoopIDs() { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_LoopIDs(Int32[] value) { }

	private void UpdateIslands() { }

}

