namespace Game.Battle.Inventory.Slot;

public class InventoryItemDelayLockView : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup _canvasGroup; //Field offset: 0x20
	[SerializeField]
	private AlphaCanvasGroupTweenAnimation _loopAnimation; //Field offset: 0x28

	public bool IsPlaying
	{
		 get { } //Length: 27
	}

	public InventoryItemDelayLockView() { }

	public bool get_IsPlaying() { }

	private void OnDisable() { }

	public void Play() { }

	public void Stop() { }

}

