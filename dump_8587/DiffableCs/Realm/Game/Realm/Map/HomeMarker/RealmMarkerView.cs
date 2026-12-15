namespace Game.Realm.Map.HomeMarker;

public class RealmMarkerView : MonoBehaviour
{
	[SerializeField]
	[Space]
	protected RectTransform _rectTransform; //Field offset: 0x20
	[SerializeField]
	[Space]
	private float _closeScale; //Field offset: 0x28
	[SerializeField]
	private float _farScale; //Field offset: 0x2C
	[SerializeField]
	private Vector2 _closeOffset; //Field offset: 0x30
	[SerializeField]
	private Vector2 _farOffset; //Field offset: 0x38
	private float _lastZoom; //Field offset: 0x40

	public Vector2 PointOffset
	{
		 get { } //Length: 87
	}

	public RealmMarkerView() { }

	public Vector2 get_PointOffset() { }

	public void SetPosition(Vector2 viewportPosition) { }

	public void SetZoom(float normalizedValue) { }

}

