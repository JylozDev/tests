namespace Game.Battle.Ui.MoveDpad;

public class MoveDpadView : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	[SerializeField]
	private RectTransform _dpadArea; //Field offset: 0x20
	[SerializeField]
	private RectTransform _dpadHandle; //Field offset: 0x28
	[SerializeField]
	private float _range; //Field offset: 0x30
	[SerializeField]
	private bool _invertXOutputValue; //Field offset: 0x34
	[SerializeField]
	private bool _invertYOutputValue; //Field offset: 0x35
	[SerializeField]
	private GameObject _sprintTip; //Field offset: 0x38
	private Vector2 _firstTouch; //Field offset: 0x40
	private Vector2 _value; //Field offset: 0x48
	private Vector2 _startDpadAreaPosition; //Field offset: 0x50
	private bool _isSprintIntended; //Field offset: 0x58
	private float _sqrRange; //Field offset: 0x5C

	public MoveDpadView() { }

	private Vector2 ApplyInversionFilter(Vector2 position) { }

	private void Awake() { }

	private float InvertValue(float value) { }

	private void MoveToZero() { }

	private void OnDisable() { }

	public bool ReadSprint() { }

	public Vector2 ReadValue() { }

	public void SetSprint(bool isSprinting) { }

	private void SetValue(Vector2 position) { }

	private override void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(PointerEventData eventData) { }

}

