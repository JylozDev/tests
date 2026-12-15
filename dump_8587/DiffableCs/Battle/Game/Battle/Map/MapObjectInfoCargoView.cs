namespace Game.Battle.Map;

public class MapObjectInfoCargoView : MonoBehaviour
{
	[SerializeField]
	private TextLabel<Int32> _cargoBonusText; //Field offset: 0x20

	public MapObjectInfoCargoView() { }

	public void SetCargoSellingBonus(int bonus) { }

}

