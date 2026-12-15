namespace Tripolygon.UModelerX.Runtime;

public class RiggingRootChangeCommand : RiggingCommand
{
	[CompilerGenerated]
	[SerializeField]
	private Transform <ModelTransform>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Transform <RootBone>k__BackingField; //Field offset: 0x68

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public Transform ModelTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Transform RootBone
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RiggingRootChangeCommand() { }

	public RiggingRootChangeCommand(Transform inModelTransform, Transform inRootBone) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Transform get_ModelTransform() { }

	[CompilerGenerated]
	public Transform get_RootBone() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_ModelTransform(Transform value) { }

	[CompilerGenerated]
	public void set_RootBone(Transform value) { }

}

