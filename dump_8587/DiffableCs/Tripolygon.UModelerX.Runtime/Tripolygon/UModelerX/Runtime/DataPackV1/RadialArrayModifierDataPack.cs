namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class RadialArrayModifierDataPack : UMXModifierDataPack
{
	[Key(4)]
	public ERotateAxis rotateAxis; //Field offset: 0x30
	[Key(5)]
	public LengthType lengthType; //Field offset: 0x34
	[Key(6)]
	public int batchCount; //Field offset: 0x38
	[Key(7)]
	public float offset; //Field offset: 0x3C
	[Key(8)]
	public float angle; //Field offset: 0x40
	[Key(9)]
	public Nullable<Vector3> normalizedDirection; //Field offset: 0x44

	[IgnoreMember]
	public virtual Type ModifierType
	{
		 get { } //Length: 77
	}

	public RadialArrayModifierDataPack() { }

	public virtual void Deserialize(OperatorModifier modifier) { }

	public virtual Type get_ModifierType() { }

	public virtual void Serialize(OperatorModifier operatorModifier) { }

}

