namespace Tripolygon.UModelerX.UModelerClassic;

public class UVIslandManager
{
	[SerializeField]
	private List<UVIsland> uvislands_; //Field offset: 0x10
	[SerializeField]
	private Byte[] uvislandsStream_; //Field offset: 0x18

	public UVIslandManager() { }

	public void AfterDeserialize(int editMeshVersion) { }

}

