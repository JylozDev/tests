namespace Tripolygon.UModelerX.Runtime.DataPackV1;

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
	[Key(4)]
	public PathDataPack skinnedMeshRendererRootBoneName; //Field offset: 0x20
	[Key(5)]
	public RiggingAvatarDataPack riggingAvatarData; //Field offset: 0x28
	[Key(6)]
	public UMXTRSDataPack[] allBonesPoseLocalTRS; //Field offset: 0x48

	internal void Deserialize(RiggingData riggingData) { }

	public void Serialize(RiggingData riggingData) { }

}

