namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct ShellModifierDataPack : UMXModifierDataPack
{
	[Key(0)]
	public float innerAmount; //Field offset: 0x0
	[Key(1)]
	public float outerAmount; //Field offset: 0x4
	[Key(2)]
	public int segments; //Field offset: 0x8
	[Key(3)]
	public bool previewOverlay; //Field offset: 0xC

	[IgnoreMember]
	public override Type ModifierType
	{
		 get { } //Length: 77
	}

	public override void Deserialize(UMXModifier modifier) { }

	public override Type get_ModifierType() { }

	public void Serialize(ShellModifier modifier) { }

}

