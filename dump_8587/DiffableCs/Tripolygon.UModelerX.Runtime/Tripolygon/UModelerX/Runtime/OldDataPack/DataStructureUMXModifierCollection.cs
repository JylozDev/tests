namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureUMXModifierCollection
{
	[SerializeReference]
	private List<Int32> modifierList; //Field offset: 0x10
	[SerializeField]
	public int currentIndex; //Field offset: 0x18

	public DataStructureUMXModifierCollection() { }

}

