namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class RiggingAavatarHumanBoneExtraDataPack : IRiggingBoneExtraDataPack
{
	[Key(0)]
	public int avatarHumanBoneIndex; //Field offset: 0x10
	[Key(1)]
	public Vector3 Min; //Field offset: 0x14
	[Key(2)]
	public Vector3 Max; //Field offset: 0x20
	[Key(3)]
	public Vector3 Center; //Field offset: 0x2C
	[Key(4)]
	public float AxisLength; //Field offset: 0x38
	[Key(5)]
	public bool UseDefaultValues; //Field offset: 0x3C

	[IgnoreMember]
	public override Type DataType
	{
		 get { } //Length: 77
	}

	public RiggingAavatarHumanBoneExtraDataPack() { }

	public override void Deserialize(ref IRiggingBoneExtraData boneExtraData) { }

	public override Type get_DataType() { }

	public void Serialize(IRiggingBoneExtraData boneExtraData) { }

}

