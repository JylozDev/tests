namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[Union(0, typeof(RiggingEnvelopeDataPack))]
[Union(1, typeof(RiggingAutoWeightDataPack))]
[Union(2, typeof(RiggingIKDataPack))]
[Union(3, typeof(RiggingPoseDataPack))]
[Union(4, typeof(RiggingAavatarHumanBoneExtraDataPack))]
[Union(5, typeof(RiggingAavatarSkeletonExtraDataPack))]
public interface IRiggingBoneExtraDataPack
{

	public Type DataType
	{
		 get { } //Length: 0
	}

	public void Deserialize(ref IRiggingBoneExtraData boneExtraData) { }

	public Type get_DataType() { }

}

