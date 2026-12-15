namespace Game.Battle.Ui.Look;

public class LookView : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
	[SerializeField]
	private float _scale; //Field offset: 0x20
	[SerializeField]
	private bool _inversionX; //Field offset: 0x24
	[SerializeField]
	private bool _inversionY; //Field offset: 0x25
	private Vector2 _look; //Field offset: 0x28
	private Vector2 _modifier; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsDragged>k__BackingField; //Field offset: 0x38

	public private bool IsDragged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public LookView() { }

	[CompilerGenerated]
	public bool get_IsDragged() { }

	private void LateUpdate() { }

	public Vector2 ReadValue() { }

	[CompilerGenerated]
	private void set_IsDragged(bool value) { }

	private void Start() { }

	private override void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(PointerEventData eventData) { }

}

