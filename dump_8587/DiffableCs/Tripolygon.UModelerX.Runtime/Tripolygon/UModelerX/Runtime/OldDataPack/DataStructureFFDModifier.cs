namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureFFDModifier : DataStructureOperatorModifier
{
	internal struct DataStructureFFDCageMesh
	{
		internal struct InstanceIDCage
		{
			public int instanceID; //Field offset: 0x0

		}

		public InstanceIDCage ffdModifier; //Field offset: 0x0
		public InstanceIDCage mesh; //Field offset: 0x4

	}

	internal struct Properties
	{
		public Vector3[] Points; //Field offset: 0x0
		public Vector3 BoundMin; //Field offset: 0x8
		public Vector3 BoundMax; //Field offset: 0x14

	}

	[SerializeField]
	public Properties properties; //Field offset: 0x78
	[SerializeField]
	public DataStructureFFDCageMesh cageMesh; //Field offset: 0x98

	public DataStructureFFDModifier() { }

	public virtual void Deserialize(UMXModifier modifier) { }

}

