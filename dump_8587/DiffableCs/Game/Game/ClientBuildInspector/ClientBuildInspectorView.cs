namespace Game.ClientBuildInspector;

public class ClientBuildInspectorView : MonoBehaviour
{
	[SerializeField]
	private ClickButtonView _saveButton; //Field offset: 0x20
	private Action _saveAction; //Field offset: 0x28

	public bool IsShown
	{
		 get { } //Length: 35
	}

	public ClientBuildInspectorView() { }

	public bool get_IsShown() { }

	public void Hide() { }

	public void Show(Action saveAction) { }

	private void Update() { }

}

