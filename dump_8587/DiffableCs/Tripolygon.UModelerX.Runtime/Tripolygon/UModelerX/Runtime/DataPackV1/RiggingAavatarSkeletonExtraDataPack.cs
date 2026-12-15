namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class RiggingAavatarSkeletonExtraDataPack : IRiggingBoneExtraDataPack
{
	[Key(0)]
	public UMXTRSDataPack avatarSkeletonTRS; //Field offset: 0x10

	[IgnoreMember]
	public override Type DataType
	{
		 get { } //Length: 77
	}

	public RiggingAavatarSkeletonExtraDataPack() { }

	public override void Deserialize(ref IRiggingBoneExtraData boneExtraData) { }

	public override Type get_DataType() { }

	public void Serialize(IRiggingBoneExtraData boneExtraData) { }

}

