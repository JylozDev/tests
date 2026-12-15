namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructurePushModifier : DataStructureOperatorModifier
{
	[SerializeField]
	public float pushSize; //Field offset: 0x78

	public DataStructurePushModifier() { }

	public virtual void Deserialize(UMXModifier modifier) { }

}

