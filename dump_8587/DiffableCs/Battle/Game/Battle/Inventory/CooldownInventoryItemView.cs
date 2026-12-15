namespace Game.Battle.Inventory;

public class CooldownInventoryItemView : MonoBehaviour
{
	[SerializeField]
	private MinSecTimerView _cooldown; //Field offset: 0x20

	public CooldownInventoryItemView() { }

	public void SetTime(TimeSpan timeSpan) { }

}

