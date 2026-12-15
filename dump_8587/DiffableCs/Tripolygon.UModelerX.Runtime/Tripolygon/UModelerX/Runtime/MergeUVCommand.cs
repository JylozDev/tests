namespace Tripolygon.UModelerX.Runtime;

public class MergeUVCommand : UVEditorCompositeCommand
{
	[SerializeField]
	private List<Int32> faceUpdateBackup; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <UVIDList>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private List<Int32> <LoopIDList>k__BackingField; //Field offset: 0x70

	public List<Int32> LoopIDList
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<Int32> UVIDList
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MergeUVCommand() { }

	public MergeUVCommand(IEnumerable<Int32> inUVIDList) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public List<Int32> get_LoopIDList() { }

	[CompilerGenerated]
	public List<Int32> get_UVIDList() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_LoopIDList(List<Int32> value) { }

	[CompilerGenerated]
	public void set_UVIDList(List<Int32> value) { }

	private void UpdateIslands() { }

	protected void UpdateLoops() { }

}

