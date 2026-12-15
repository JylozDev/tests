namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct RiggingDataPack
{
	[Key(0)]
	public UMXTRSDataPack[] allBonesPoseTRS; //Field offset: 0x0
	[Key(1)]
	public PathDataPack[] allBonesPoseName; //Field offset: 0x8
	[Key(2)]
	public PathDataPack rootBoneName; //Field offset: 0x10
	[Key(3)]
	public RiggingExtraDataPack[] allRiggingExtraData; //Field offset: 0x18

	internal void Deserialize(RiggingData riggingData) { }

	public void Serialize(RiggingData riggingData) { }

}

