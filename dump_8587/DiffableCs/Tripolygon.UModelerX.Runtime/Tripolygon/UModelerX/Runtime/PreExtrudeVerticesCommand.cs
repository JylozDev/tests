namespace Tripolygon.UModelerX.Runtime;

public class PreExtrudeVerticesCommand : UMXCompositeCommand
{
	[SerializeField]
	public bool SelectVertices; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <VertexIDs>k__BackingField; //Field offset: 0x68

	public Int32[] VertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PreExtrudeVerticesCommand() { }

	public PreExtrudeVerticesCommand(List<Int32> inVertexIDs, bool bInSelectVertices = true) { }

	public virtual void BackupData() { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public Int32[] get_VertexIDs() { }

	[CompilerGenerated]
	public void set_VertexIDs(Int32[] value) { }

}

