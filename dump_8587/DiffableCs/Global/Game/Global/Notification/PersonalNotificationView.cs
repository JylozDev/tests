namespace Game.Global.Notification;

public class PersonalNotificationView : MonoBehaviour, INotificationView
{
	[SerializeField]
	private TextMeshProUGUI _text; //Field offset: 0x20
	[SerializeField]
	private Animation _animation; //Field offset: 0x28
	private GameObject _gameObject; //Field offset: 0x30
	private Transform _transform; //Field offset: 0x38

	public GameObject GameObject
	{
		 get { } //Length: 63
	}

	public override bool IsActive
	{
		 get { } //Length: 112
	}

	public Transform Transform
	{
		 get { } //Length: 63
	}

	public PersonalNotificationView() { }

	public GameObject get_GameObject() { }

	public override bool get_IsActive() { }

	public Transform get_Transform() { }

	private void OnDisable() { }

	public override void Reset() { }

	public void SetMessage(string text) { }

	private void Update() { }

}

