namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class BendModifierDataPack : UMXModifierDataPack
{
	[Key(4)]
	public float Angle; //Field offset: 0x30
	[Key(5)]
	public float Direction; //Field offset: 0x34
	[Key(6)]
	public EBendAxis BendAxis; //Field offset: 0x38
	[Key(7)]
	public bool LimitEffect; //Field offset: 0x3C
	[Key(8)]
	public float UpperLimit; //Field offset: 0x40
	[Key(9)]
	public float LowerLimit; //Field offset: 0x44
	[Key(10)]
	public Vector3 Pivot; //Field offset: 0x48

	[IgnoreMember]
	public virtual Type ModifierType
	{
		 get { } //Length: 77
	}

	public BendModifierDataPack() { }

	public virtual void Deserialize(OperatorModifier modifier) { }

	public virtual Type get_ModifierType() { }

	public virtual void Serialize(OperatorModifier operatorModifier) { }

}

