namespace Game.Battle.OBBScope;

public class ObbScope : MonoBehaviour
{
	[SerializeField]
	public List<OBBBox> Boxes; //Field offset: 0x20

	public ObbScope() { }

	[CompilerGenerated]
	private OBB <GetScope>b__1_0(OBBBox box) { }

	public IEnumerable<OBB> GetScope() { }

}

