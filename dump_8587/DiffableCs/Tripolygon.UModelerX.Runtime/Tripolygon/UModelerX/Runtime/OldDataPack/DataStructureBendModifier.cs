namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureBendModifier : DataStructureOperatorModifier
{
	internal enum EBendAxis : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	internal struct Properties
	{
		public float Angle; //Field offset: 0x0
		public float Direction; //Field offset: 0x4
		public EBendAxis BendAxis; //Field offset: 0x8
		public bool LimitEffect; //Field offset: 0xC
		public float UpperLimit; //Field offset: 0x10
		public float LowerLimit; //Field offset: 0x14
		public Vector3 Pivot; //Field offset: 0x18

	}

	public Properties properties; //Field offset: 0x78

	public DataStructureBendModifier() { }

	public virtual void Deserialize(UMXModifier modifier) { }

}

