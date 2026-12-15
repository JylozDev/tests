namespace Models.Models.Skeleton;

public class SkeletonModel
{
	private SkeletonConfig _skeletonDescription; //Field offset: 0x10
	private Single[] _bonesData; //Field offset: 0x18

	public SkeletonConfig Description
	{
		 get { } //Length: 5
	}

	public SkeletonModel() { }

	public void ChangeBoneModelOrientation(int boneIndex, in Quaternion diff) { }

	public void ChangeBoneModelOrientationWithoutHierarchyUpdate(int boneIndex, in Quaternion diff) { }

	public SkeletonConfig get_Description() { }

	public void GetBoneData(int boneIndex, out Quaternion localPositionOrientation, out Quaternion modelOrientation, out float length) { }

	public void GetBoneData(int boneIndex, Span<Single> destination) { }

	public void GetBonesData(Span<Single> destination) { }

	public float GetLength(int boneIndex) { }

	public Quaternion GetLocalPositionOrientation(int boneIndex) { }

	private Span<Single> GetLocalPositionOrientationData(int boneIndex) { }

	public Quaternion GetModelOrientation(int boneIndex) { }

	private Span<Single> GetModelOrientationData(int boneIndex) { }

	public void SetSkeleton(SkeletonConfig skeletonDescription, in ReadOnlySpan<Single>& bonesData) { }

}

