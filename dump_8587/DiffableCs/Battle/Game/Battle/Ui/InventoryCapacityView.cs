namespace Game.Battle.Ui;

public class InventoryCapacityView : MonoBehaviour
{
	private const int _defaultState = 0; //Field offset: 0x0
	private const int _fullState = 1; //Field offset: 0x0
	[SerializeField]
	private float _progressPerTick; //Field offset: 0x20
	[SerializeField]
	private Image _capacityProgress; //Field offset: 0x28
	[SerializeField]
	private StateGroup _capacityState; //Field offset: 0x30
	private float _toProgress; //Field offset: 0x38

	public InventoryCapacityView() { }

	public void SetCapacity(float employedCells, float openCells, bool instance) { }

	private void Update() { }

	private void UpdateState() { }

}

