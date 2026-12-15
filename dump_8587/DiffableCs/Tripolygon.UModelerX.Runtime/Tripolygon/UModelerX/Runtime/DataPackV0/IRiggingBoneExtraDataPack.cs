namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[Union(0, typeof(RiggingEnvelopeDataPack))]
[Union(1, typeof(RiggingAutoWeightDataPack))]
[Union(2, typeof(RiggingIKDataPack))]
[Union(3, typeof(RiggingPoseDataPack))]
public interface IRiggingBoneExtraDataPack
{

	public Type DataType
	{
		 get { } //Length: 0
	}

	public void Deserialize(ref IRiggingBoneExtraData boneExtraData) { }

	public Type get_DataType() { }

}

