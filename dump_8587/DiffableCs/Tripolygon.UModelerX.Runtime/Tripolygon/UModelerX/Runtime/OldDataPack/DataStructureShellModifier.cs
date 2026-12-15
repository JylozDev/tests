namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureShellModifier : DataStructureOperatorModifier
{
	[SerializeField]
	public float innerAmount; //Field offset: 0x78
	[SerializeField]
	public float outerAmount; //Field offset: 0x7C
	[SerializeField]
	public int segments; //Field offset: 0x80
	[SerializeField]
	public bool previewOverlay; //Field offset: 0x84

	public DataStructureShellModifier() { }

	public virtual void Deserialize(UMXModifier modifier) { }

}

