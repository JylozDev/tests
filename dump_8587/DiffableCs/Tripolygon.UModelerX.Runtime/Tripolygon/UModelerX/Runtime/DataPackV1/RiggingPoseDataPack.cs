namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class RiggingPoseDataPack : IRiggingBoneExtraDataPack
{
	[Key(0)]
	public Int32[] slot; //Field offset: 0x10
	[Key(1)]
	public Vector3[] transform; //Field offset: 0x18

	[IgnoreMember]
	public override Type DataType
	{
		 get { } //Length: 77
	}

	public RiggingPoseDataPack() { }

	public override void Deserialize(ref IRiggingBoneExtraData boneExtraData) { }

	public override Type get_DataType() { }

	public void Serialize(IRiggingBoneExtraData boneExtraData) { }

}

