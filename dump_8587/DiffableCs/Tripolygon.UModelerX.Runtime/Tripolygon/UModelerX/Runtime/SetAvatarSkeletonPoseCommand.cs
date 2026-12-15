namespace Tripolygon.UModelerX.Runtime;

public class SetAvatarSkeletonPoseCommand : UMXModelerCommandBase
{

	public SetAvatarSkeletonPoseCommand() { }

	public SetAvatarSkeletonPoseCommand(UModelerXEditableMesh modelerMesh, int inBoneIndex) { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

}

