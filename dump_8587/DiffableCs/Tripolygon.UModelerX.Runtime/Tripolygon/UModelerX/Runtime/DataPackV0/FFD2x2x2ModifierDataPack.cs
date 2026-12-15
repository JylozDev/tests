namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct FFD2x2x2ModifierDataPack : UMXModifierDataPack
{
	[Key(0)]
	public FFDModifierPropertiesDataPack properties; //Field offset: 0x0

	[IgnoreMember]
	public override Type ModifierType
	{
		 get { } //Length: 77
	}

	public override void Deserialize(UMXModifier modifier) { }

	public override Type get_ModifierType() { }

	public void Serialize(FFD2x2x2Modifier modifier) { }

}

