namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class ShellModifierDataPack : UMXModifierDataPack
{
	[Key(4)]
	public float innerAmount; //Field offset: 0x30
	[Key(5)]
	public float outerAmount; //Field offset: 0x34
	[Key(6)]
	public int segments; //Field offset: 0x38
	[Key(7)]
	public bool previewOverlay; //Field offset: 0x3C
	[Key(8)]
	public bool evenThickness; //Field offset: 0x3D

	[IgnoreMember]
	public virtual Type ModifierType
	{
		 get { } //Length: 77
	}

	public ShellModifierDataPack() { }

	public virtual void Deserialize(OperatorModifier modifier) { }

	public virtual Type get_ModifierType() { }

	public virtual void Serialize(OperatorModifier operatorModifier) { }

}

