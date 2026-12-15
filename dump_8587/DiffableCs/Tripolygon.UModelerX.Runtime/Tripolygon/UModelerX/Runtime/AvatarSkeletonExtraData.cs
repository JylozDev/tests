namespace Tripolygon.UModelerX.Runtime;

public class AvatarSkeletonExtraData : IRiggingBoneExtraData
{
	[SerializeField]
	public UMXTRS avatarSkeletonLocalTRS; //Field offset: 0x10

	public AvatarSkeletonExtraData() { }

	internal void GetAvatarSkeletonData(SkeletonBone skeletonBone) { }

}

