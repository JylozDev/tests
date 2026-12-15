namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class LinearArrayModifierDataPack : UMXModifierDataPack
{
	[Key(4)]
	public LengthType lengthType; //Field offset: 0x30
	[Key(5)]
	public int batchCount; //Field offset: 0x34
	[Key(6)]
	public Vector3 direction; //Field offset: 0x38
	[Key(7)]
	public float length; //Field offset: 0x44

	[IgnoreMember]
	public virtual Type ModifierType
	{
		 get { } //Length: 77
	}

	public LinearArrayModifierDataPack() { }

	public virtual void Deserialize(OperatorModifier modifier) { }

	public virtual Type get_ModifierType() { }

	public virtual void Serialize(OperatorModifier operatorModifier) { }

}

