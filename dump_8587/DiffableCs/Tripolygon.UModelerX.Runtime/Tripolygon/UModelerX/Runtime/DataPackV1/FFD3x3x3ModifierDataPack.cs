namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class FFD3x3x3ModifierDataPack : UMXModifierDataPack
{
	[Key(4)]
	public FFDModifierPropertiesDataPack properties; //Field offset: 0x30

	[IgnoreMember]
	public virtual Type ModifierType
	{
		 get { } //Length: 77
	}

	public FFD3x3x3ModifierDataPack() { }

	public virtual void Deserialize(OperatorModifier modifier) { }

	public virtual Type get_ModifierType() { }

	public virtual void Serialize(OperatorModifier operatorModifier) { }

}

