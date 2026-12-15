namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class PushModifierDataPack : UMXModifierDataPack
{
	[Key(4)]
	public float pushSize; //Field offset: 0x30

	[IgnoreMember]
	public virtual Type ModifierType
	{
		 get { } //Length: 77
	}

	public PushModifierDataPack() { }

	public virtual void Deserialize(OperatorModifier modifier) { }

	public virtual Type get_ModifierType() { }

	public virtual void Serialize(OperatorModifier operatorModifier) { }

}

