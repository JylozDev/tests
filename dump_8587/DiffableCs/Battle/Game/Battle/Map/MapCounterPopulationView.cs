namespace Game.Battle.Map;

public class MapCounterPopulationView : MonoBehaviour
{
	private enum PopulationCounterState : int
	{
		Available = 0,
		Unavailable = 1,
	}

	[SerializeField]
	private TMP_Text _countText; //Field offset: 0x20
	[SerializeField]
	private TMP_Text _maxCountText; //Field offset: 0x28
	[SerializeField]
	private StateGraphicColor _populationCounterState; //Field offset: 0x30
	private int _populationCount; //Field offset: 0x38

	public MapCounterPopulationView() { }

	public void SetPopulationCounterLabel(int count, int amount) { }

	private void SetPopulationCounterState(PopulationCounterState state) { }

}

