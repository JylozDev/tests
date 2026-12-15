namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct FFD3x3x3ModifierDataPack : UMXModifierDataPack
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

	public void Serialize(FFD3x3x3Modifier modifier) { }

}

