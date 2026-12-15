namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct BoneWeightDataPack
{
	[Key(0)]
	public Int32[] boneIndex; //Field offset: 0x0
	[Key(1)]
	public Single[] boneWeight; //Field offset: 0x8

	public void Deserialize(ref BoneWeight boneWeight) { }

	public void Serialize(BoneWeight boneWeight) { }

	public void Serialize(BoneWeight1[] boneWeight) { }

}

