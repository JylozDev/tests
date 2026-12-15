namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct RiggingAvatarDataPack
{
	[Key(0)]
	public float upperArmTwist; //Field offset: 0x0
	[Key(1)]
	public float lowerArmTwist; //Field offset: 0x4
	[Key(2)]
	public float upperLegTwist; //Field offset: 0x8
	[Key(3)]
	public float lowerLegTwist; //Field offset: 0xC
	[Key(4)]
	public float armStretch; //Field offset: 0x10
	[Key(5)]
	public float legStretch; //Field offset: 0x14
	[Key(6)]
	public float feetSpacing; //Field offset: 0x18
	[Key(7)]
	public bool hasTranslationDoF; //Field offset: 0x1C

	public void Deserialize(ref RiggingData riggingData) { }

	public void Serialize(RiggingData riggingData) { }

}

