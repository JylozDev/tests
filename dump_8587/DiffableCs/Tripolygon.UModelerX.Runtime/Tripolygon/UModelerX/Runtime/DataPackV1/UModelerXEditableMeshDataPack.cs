namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct UModelerXEditableMeshDataPack : UModelerXEditableMeshDataPack
{
	[Key(0)]
	public SourceMeshDataPack sourceMesh; //Field offset: 0x0
	[Key(1)]
	public UMXModifierDataPack[] modifiers; //Field offset: 0x190
	[Key(2)]
	public int modifiersCurrentIndex; //Field offset: 0x198
	[Key(3)]
	public TexturePaintDataPack[] texturepaintdata; //Field offset: 0x1A0
	[Key(4)]
	public int materialIndex; //Field offset: 0x1A8
	[Key(5)]
	public UnityMaterialObjectLink[] materials; //Field offset: 0x1B0
	[Key(6)]
	public UModelerXEditableMeshOptionDataPack options; //Field offset: 0x1B8
	[Key(7)]
	public UModelerXHotspotObjectLink hotspotObjectLink; //Field offset: 0x1C8

	public override void Deserialize(ref UModelerXEditableMesh modelerMesh) { }

	public override void Serialize(UModelerXEditableMesh modelerMesh) { }

}

