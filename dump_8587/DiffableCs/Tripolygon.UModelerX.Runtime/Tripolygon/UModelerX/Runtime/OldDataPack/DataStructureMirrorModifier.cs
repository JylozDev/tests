namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureMirrorModifier : DataStructureOperatorModifier
{
	internal struct Properties
	{
		public MirrorAxis mirrorAxis; //Field offset: 0x0
		public bool flip; //Field offset: 0x4
		public int angle; //Field offset: 0x8
		public float distance; //Field offset: 0xC
		public bool displayOverlayInSourceMesh; //Field offset: 0x10

	}

	[SerializeField]
	public bool mirrorInit; //Field offset: 0x78
	[SerializeField]
	public Vector3 mirrorPlaneInitCenter; //Field offset: 0x7C
	[SerializeField]
	public Vector3[] PlaneRect; //Field offset: 0x88
	public Properties properties; //Field offset: 0x90

	public DataStructureMirrorModifier() { }

	public virtual void Deserialize(UMXModifier modifier) { }

}

