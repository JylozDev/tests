namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class SubdivideModifierDataPack : UMXModifierDataPack
{
	[Key(4)]
	public int Level; //Field offset: 0x30
	[Key(5)]
	public VtxBoundaryInterpolation interpolation; //Field offset: 0x34
	[Key(6)]
	public FVarLinearInterpolation fVarLinearInterpolation; //Field offset: 0x38
	[Key(7)]
	public bool autoSmoothingGroup; //Field offset: 0x3C

	[IgnoreMember]
	public virtual Type ModifierType
	{
		 get { } //Length: 77
	}

	public SubdivideModifierDataPack() { }

	public virtual void Deserialize(OperatorModifier modifier) { }

	public virtual Type get_ModifierType() { }

	public virtual void Serialize(OperatorModifier operatorModifier) { }

}

