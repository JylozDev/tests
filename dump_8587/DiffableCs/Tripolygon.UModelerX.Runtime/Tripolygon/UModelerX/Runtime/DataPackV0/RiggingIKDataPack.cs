namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public class RiggingIKDataPack : IRiggingBoneExtraDataPack
{
	[Key(0)]
	public bool IsIKTarget; //Field offset: 0x10
	[Key(1)]
	public Vector3 PolePosition; //Field offset: 0x14

	[IgnoreMember]
	public override Type DataType
	{
		 get { } //Length: 77
	}

	public RiggingIKDataPack() { }

	public override void Deserialize(ref IRiggingBoneExtraData boneExtraData) { }

	public override Type get_DataType() { }

	public void Serialize(IRiggingBoneExtraData boneExtraData) { }

}

