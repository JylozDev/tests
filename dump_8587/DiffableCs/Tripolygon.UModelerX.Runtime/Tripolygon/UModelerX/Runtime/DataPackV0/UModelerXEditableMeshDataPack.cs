namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct UModelerXEditableMeshDataPack : UModelerXEditableMeshDataPack
{
	[Key(0)]
	public SourceMeshDataPack sourceMesh; //Field offset: 0x0
	[Key(1)]
	public UMXModifierDataPack[] modifiers; //Field offset: 0x158
	[Key(2)]
	public int modifiersCurrentIndex; //Field offset: 0x160
	[Key(3)]
	public TexturePaintDataPack[] texturepaintdata; //Field offset: 0x168
	[Key(4)]
	public int materialIndex; //Field offset: 0x170
	[Key(5)]
	public UnityMaterialObjectLink[] materials; //Field offset: 0x178
	[Key(6)]
	public UModelerXEditableMeshOptionDataPack options; //Field offset: 0x180

	public override void Deserialize(ref UModelerXEditableMesh modelerMesh) { }

	public override void Serialize(UModelerXEditableMesh modelerMesh) { }

}

