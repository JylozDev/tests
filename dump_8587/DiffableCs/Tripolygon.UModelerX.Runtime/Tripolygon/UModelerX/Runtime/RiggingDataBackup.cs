namespace Tripolygon.UModelerX.Runtime;

public class RiggingDataBackup : ScriptableObject
{
	[SerializeField]
	public Transform modelTransform; //Field offset: 0x18
	[SerializeField]
	public Transform rootBone; //Field offset: 0x20
	[SerializeField]
	public Transform skinnedMeshRendererRootBone; //Field offset: 0x28
	[SerializeField]
	public RiggingBoneBackup rootRiggingBone; //Field offset: 0x30
	[SerializeField]
	public List<RiggingBoneBackup> riggingBoneList; //Field offset: 0x38
	[SerializeField]
	public UMXTRS[] AllBonesPoseTRS; //Field offset: 0x40
	[SerializeField]
	public UMXTRS[] AllBonesPoseLocalTRS; //Field offset: 0x48
	[SerializeField]
	public Transform[] allBonesTransform; //Field offset: 0x50
	[SerializeField]
	public RiggingExtraDataCollection[] RiggingDataCollection; //Field offset: 0x58
	[SerializeField]
	public RiggingAllTransformPathData AllTransformNames; //Field offset: 0x60
	[SerializeField]
	public PathData rootBoneName; //Field offset: 0x78
	[SerializeField]
	public PathData skinnedMeshRendererRootBoneName; //Field offset: 0x80
	[SerializeField]
	public Matrix4x4[] bindBonesPose; //Field offset: 0x88
	[SerializeField]
	public PathData[] bindBonesName; //Field offset: 0x90

	public RiggingDataBackup() { }

}

