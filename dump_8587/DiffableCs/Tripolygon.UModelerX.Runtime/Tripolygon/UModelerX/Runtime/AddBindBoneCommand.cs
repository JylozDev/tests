namespace Tripolygon.UModelerX.Runtime;

[Obsolete]
public class AddBindBoneCommand : RiggingCommand
{
	public List<Int32> indexModifier; //Field offset: 0x60
	public int bindBoneIndex; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Transform <BoneTransform>k__BackingField; //Field offset: 0x70

	public Transform BoneTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public AddBindBoneCommand() { }

	public AddBindBoneCommand(Transform inBoneTransform) { }

	[CompilerGenerated]
	public Transform get_BoneTransform() { }

	public virtual EdBuildHint get_BuildHint() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_BoneTransform(Transform value) { }

}

