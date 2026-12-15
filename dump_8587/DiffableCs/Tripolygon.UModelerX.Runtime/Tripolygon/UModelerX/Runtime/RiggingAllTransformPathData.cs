namespace Tripolygon.UModelerX.Runtime;

public struct RiggingAllTransformPathData
{
	[SerializeField]
	public PathData[] allBonesPoseName; //Field offset: 0x0
	[SerializeField]
	public PathData rootBoneName; //Field offset: 0x8
	[SerializeField]
	public PathData skinnedMeshRendererRootBoneName; //Field offset: 0x10

	public void Clear() { }

	public RiggingAllTransformPathData Clone() { }

	public void Copy(RiggingAllTransformPathData source) { }

	public bool Equal(RiggingAllTransformPathData target) { }

	internal int IndexOf(PathData boneName) { }

	internal int IndexOf(string boneName) { }

	public void MakeAllBoneNames(Transform inModelerRootTransform, Transform inRootBone, Transform inSkinnedMeshRendererRootBoneName) { }

	public void SetAllBoneNames(RiggingBoneTree boneTree) { }

	public void SetRootBoneName(PathData inRootBoneName, PathData inSkinnedMeshRendererRootBoneName) { }

	public virtual string ToString() { }

}

