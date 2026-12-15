namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public class RiggingAutoWeightDataPack : IRiggingBoneExtraDataPack
{
	[Key(0)]
	public bool IsExclude; //Field offset: 0x10

	[IgnoreMember]
	public override Type DataType
	{
		 get { } //Length: 77
	}

	public RiggingAutoWeightDataPack() { }

	public override void Deserialize(ref IRiggingBoneExtraData boneExtraData) { }

	public override Type get_DataType() { }

	public void Serialize(IRiggingBoneExtraData boneExtraData) { }

}

