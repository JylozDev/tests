namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class MirrorModifierDataPack : UMXModifierDataPack
{
	[Key(4)]
	public MirrorAxis mirrorAxis; //Field offset: 0x30
	[Key(5)]
	public bool flip; //Field offset: 0x34
	[Key(6)]
	public int angle; //Field offset: 0x38
	[Key(7)]
	public float distance; //Field offset: 0x3C
	[Key(8)]
	public bool displayOverlayInSourceMesh; //Field offset: 0x40
	[Key(9)]
	public bool mirrorInit; //Field offset: 0x41
	[Key(10)]
	public Vector3 mirrorPlaneInitCenter; //Field offset: 0x44
	[Key(11)]
	public Vector3[] PlaneRect; //Field offset: 0x50
	[Key(12)]
	public bool LockWorldOrigin; //Field offset: 0x58

	[IgnoreMember]
	public virtual Type ModifierType
	{
		 get { } //Length: 77
	}

	public MirrorModifierDataPack() { }

	public virtual void Deserialize(OperatorModifier modifier) { }

	public virtual Type get_ModifierType() { }

	public virtual void Serialize(OperatorModifier operatorModifier) { }

}

