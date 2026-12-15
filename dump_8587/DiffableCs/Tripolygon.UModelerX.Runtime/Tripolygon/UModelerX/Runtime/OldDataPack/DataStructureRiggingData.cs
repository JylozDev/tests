namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureRiggingData
{
	[FormerlySerializedAs("bindAllPosesTRS")]
	[SerializeField]
	public DataStructureUMXTRS[] AllBonesPoseTRS; //Field offset: 0x10
	[FormerlySerializedAs("bindAllTransform")]
	[SerializeField]
	private Transform[] allBonesTransform; //Field offset: 0x18
	[FormerlySerializedAs("riggingEnvelopes")]
	[SerializeField]
	private DataStructureRiggingEnvelopeData[] allRiggingEnvelopes; //Field offset: 0x20
	[FormerlySerializedAs("bindAllPosesNames")]
	[SerializeField]
	public DataStructurePathData[] allBonesPoseName; //Field offset: 0x28
	public RiggingAllTransformPathData AllTransformNames; //Field offset: 0x30
	[SerializeField]
	public DataStructurePathData rootBoneName; //Field offset: 0x48
	[FormerlySerializedAs("bindPoses")]
	[SerializeField]
	public Matrix4x4[] bindBonesPose; //Field offset: 0x50
	[FormerlySerializedAs("boneNames")]
	[SerializeField]
	public DataStructurePathData[] bindBonesName; //Field offset: 0x58

	public DataStructureRiggingData() { }

	public void Deserialize(RiggingData riggingData) { }

}

