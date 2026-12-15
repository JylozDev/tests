namespace Tripolygon.UModelerX.Runtime;

public class KillUVCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private int <UVID>k__BackingField; //Field offset: 0x58

	public int UVID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public KillUVCommand(int inUVID) { }

	public virtual void BackupData() { }

	[CompilerGenerated]
	public int get_UVID() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_UVID(int value) { }

	public virtual bool Verify() { }

}

