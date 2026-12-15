namespace Game.Battle.Ui.Look;

public class LookViewOnScreenControl : OnScreenControl, IDragHandler, IEventSystemHandler
{
	[InputControl(layout = "Vector2")]
	[SerializeField]
	private string _controlPath; //Field offset: 0x38
	[SerializeField]
	private float _scale; //Field offset: 0x40

	protected virtual string controlPathInternal
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public LookViewOnScreenControl() { }

	protected virtual string get_controlPathInternal() { }

	protected virtual void set_controlPathInternal(string value) { }

	private override void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData) { }

}

