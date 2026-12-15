namespace Tripolygon.UModelerX.Runtime;

public class ActivateRiggingCommand : RiggingCommand
{
	[SerializeField]
	private bool backupActivate; //Field offset: 0x60
	[SerializeField]
	public Transform AnimationRoot; //Field offset: 0x68
	[SerializeField]
	public Transform SkinnedMeshRoot; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private bool <IsActivate>k__BackingField; //Field offset: 0x78

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public bool IsActivate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ActivateRiggingCommand() { }

	public ActivateRiggingCommand(bool inIsActivate) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public bool get_IsActivate() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_IsActivate(bool value) { }

}

