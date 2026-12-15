namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class RiggingEnvelopeDataPack : IRiggingBoneExtraDataPack
{
	[Key(0)]
	public bool IsEnable; //Field offset: 0x10
	[Key(1)]
	public Vector3 startPosition; //Field offset: 0x14
	[Key(2)]
	public Vector3 endPosition; //Field offset: 0x20
	[Key(3)]
	public float startRadius; //Field offset: 0x2C
	[Key(4)]
	public float endRadius; //Field offset: 0x30
	[Key(5)]
	public float startInnerRadius; //Field offset: 0x34
	[Key(6)]
	public float endInnerRadius; //Field offset: 0x38

	[IgnoreMember]
	public override Type DataType
	{
		 get { } //Length: 77
	}

	public RiggingEnvelopeDataPack() { }

	public override void Deserialize(ref IRiggingBoneExtraData boneExtraData) { }

	public override Type get_DataType() { }

	public void Serialize(IRiggingBoneExtraData boneExtraData) { }

}

