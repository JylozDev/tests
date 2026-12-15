namespace UI;

public class RegenerationBarView : MonoBehaviour
{
	[SerializeField]
	private GameObject _gameObject; //Field offset: 0x20
	[SerializeField]
	private Image _progress; //Field offset: 0x28

	public RegenerationBarView() { }

	public void SetActive(bool active) { }

	public void SetProgress(float progress) { }

}

