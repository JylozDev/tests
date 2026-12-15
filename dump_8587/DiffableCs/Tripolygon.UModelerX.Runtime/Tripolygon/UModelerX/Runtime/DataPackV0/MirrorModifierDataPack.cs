namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct MirrorModifierDataPack : UMXModifierDataPack
{
	[Key(0)]
	public MirrorAxis mirrorAxis; //Field offset: 0x0
	[Key(1)]
	public bool flip; //Field offset: 0x4
	[Key(2)]
	public int angle; //Field offset: 0x8
	[Key(3)]
	public float distance; //Field offset: 0xC
	[Key(4)]
	public bool displayOverlayInSourceMesh; //Field offset: 0x10
	[Key(5)]
	public bool mirrorInit; //Field offset: 0x11
	[Key(6)]
	public Vector3 mirrorPlaneInitCenter; //Field offset: 0x14
	[Key(7)]
	public Vector3[] PlaneRect; //Field offset: 0x20

	[IgnoreMember]
	public override Type ModifierType
	{
		 get { } //Length: 77
	}

	public override void Deserialize(UMXModifier modifier) { }

	public override Type get_ModifierType() { }

	public void Serialize(MirrorModifier modifier) { }

}

