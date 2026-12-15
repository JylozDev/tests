namespace Game.Realm.Sectors;

public class RealmPopulationView : MonoBehaviour
{
	[SerializeField]
	private MeshRenderer[] _population; //Field offset: 0x20
	private int _wasPopulationAmount; //Field offset: 0x28
	private Material _defaultUser; //Field offset: 0x30
	private Material _firstUser; //Field offset: 0x38

	public RealmPopulationView() { }

	public void SetPopulation(int populationAmount, Material defaultUser, Material firstUser) { }

}

