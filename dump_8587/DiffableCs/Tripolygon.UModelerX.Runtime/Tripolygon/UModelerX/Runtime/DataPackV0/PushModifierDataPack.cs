namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct PushModifierDataPack : UMXModifierDataPack
{
	[Key(0)]
	public float pushSize; //Field offset: 0x0

	[IgnoreMember]
	public override Type ModifierType
	{
		 get { } //Length: 77
	}

	public override void Deserialize(UMXModifier modifier) { }

	public override Type get_ModifierType() { }

	public void Serialize(PushModifier modifier) { }

}

