namespace Game.Global.UI;

public class GlobalInputHoldView : MonoBehaviour
{
	[SerializeField]
	private GameObject _gameObject; //Field offset: 0x20
	[SerializeField]
	private Image _progress; //Field offset: 0x28
	private float _wasProgress; //Field offset: 0x30

	public GlobalInputHoldView() { }

	private void Awake() { }

	public void SetHoldProgress(float progress) { }

}

