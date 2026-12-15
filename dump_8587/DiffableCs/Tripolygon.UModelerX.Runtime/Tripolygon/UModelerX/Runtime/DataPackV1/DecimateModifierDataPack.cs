namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class DecimateModifierDataPack : UMXModifierDataPack
{
	[Key(4)]
	public bool PreserveBorderEdges; //Field offset: 0x30
	[Key(5)]
	public bool PreserveUVSeamEdges; //Field offset: 0x31
	[Key(6)]
	public bool PreserveUVFoldoverEdges; //Field offset: 0x32
	[Key(7)]
	public bool EnableSmartLink; //Field offset: 0x33
	[Key(8)]
	public int MaxIterationCount; //Field offset: 0x34
	[Key(9)]
	public float Agressiveness; //Field offset: 0x38
	[Key(10)]
	public float Ratio; //Field offset: 0x3C
	[Key(11)]
	public bool PreserveSurfaceCurvature; //Field offset: 0x40
	[Key(12)]
	public bool PreviewOverlay; //Field offset: 0x41
	[Key(13)]
	public bool BuildOnChange; //Field offset: 0x42

	[IgnoreMember]
	public virtual Type ModifierType
	{
		 get { } //Length: 77
	}

	public DecimateModifierDataPack() { }

	public virtual void Deserialize(OperatorModifier modifier) { }

	public virtual Type get_ModifierType() { }

	public virtual void Serialize(OperatorModifier operatorModifier) { }

}

