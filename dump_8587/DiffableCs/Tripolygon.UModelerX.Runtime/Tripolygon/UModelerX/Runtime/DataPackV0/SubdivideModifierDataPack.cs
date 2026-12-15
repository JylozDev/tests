namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct SubdivideModifierDataPack : UMXModifierDataPack
{
	[Key(0)]
	public int Level; //Field offset: 0x0
	[Key(1)]
	public VtxBoundaryInterpolation interpolation; //Field offset: 0x4
	[Key(2)]
	public FVarLinearInterpolation fVarLinearInterpolation; //Field offset: 0x8
	[Key(3)]
	public bool autoSmoothingGroup; //Field offset: 0xC

	[IgnoreMember]
	public override Type ModifierType
	{
		 get { } //Length: 77
	}

	public override void Deserialize(UMXModifier modifier) { }

	public override Type get_ModifierType() { }

	public void Serialize(SubdivideModifier modifier) { }

}

