namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct BendModifierDataPack : UMXModifierDataPack
{
	[Key(0)]
	public float Angle; //Field offset: 0x0
	[Key(1)]
	public float Direction; //Field offset: 0x4
	[Key(2)]
	public EBendAxis BendAxis; //Field offset: 0x8
	[Key(3)]
	public bool LimitEffect; //Field offset: 0xC
	[Key(4)]
	public float UpperLimit; //Field offset: 0x10
	[Key(5)]
	public float LowerLimit; //Field offset: 0x14
	[Key(6)]
	public Vector3 Pivot; //Field offset: 0x18

	[IgnoreMember]
	public override Type ModifierType
	{
		 get { } //Length: 77
	}

	public override void Deserialize(UMXModifier modifier) { }

	public override Type get_ModifierType() { }

	public void Serialize(BendModifier modifier) { }

}

