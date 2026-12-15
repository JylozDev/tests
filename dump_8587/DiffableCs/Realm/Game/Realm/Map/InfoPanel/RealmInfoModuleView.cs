namespace Game.Realm.Map.InfoPanel;

public class RealmInfoModuleView : MonoBehaviour
{
	[SerializeField]
	private GameObject _content; //Field offset: 0x20
	private Nullable<Boolean> _isActive; //Field offset: 0x28

	public RealmInfoModuleView() { }

	public void SetActive(bool value) { }

}

