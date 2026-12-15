namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureSubdivideModifier : DataStructureOperatorModifier
{
	[SerializeField]
	public int Level; //Field offset: 0x78
	[SerializeField]
	public VtxBoundaryInterpolation interpolation; //Field offset: 0x7C
	[SerializeField]
	public FVarLinearInterpolation fVarLinearInterpolation; //Field offset: 0x80
	[SerializeField]
	public bool autoSmoothingGroup; //Field offset: 0x84

	public DataStructureSubdivideModifier() { }

	public virtual void Deserialize(UMXModifier modifier) { }

}

