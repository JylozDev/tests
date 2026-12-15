namespace Game.Global.UI.Map;

public class MapView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ScrollRectClamp <ScrollView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private float <Zoom>k__BackingField; //Field offset: 0x28

	public bool IsScrolling
	{
		 get { } //Length: 136
	}

	public private ScrollRectClamp ScrollView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float Zoom
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public MapView() { }

	public bool get_IsScrolling() { }

	[CompilerGenerated]
	public ScrollRectClamp get_ScrollView() { }

	[CompilerGenerated]
	public float get_Zoom() { }

	public Vector2 GetMapNormalizedPosition(MapPosition position) { }

	private Vector2 GetMapNormalizedPositionFromMapPosition(MapContentPosition mapContentPosition) { }

	private Vector2 GetMapNormalizedPositionFromScreenPosition(Vector2 screenPosition) { }

	private Vector2 GetMapNormalizedPositionFromViewPortNormalizedPosition(Vector2 viewPortNormalizedPosition) { }

	public Vector2 GetScreenPositionFromMapNormalizedPosition(Vector2 normalizedPosition) { }

	[CompilerGenerated]
	private void set_ScrollView(ScrollRectClamp value) { }

	[CompilerGenerated]
	private void set_Zoom(float value) { }

	public void SetAnchor(MapPosition position) { }

	public void SetPosition(MapPosition position) { }

	public void SetSize(Vector2 sizeDelta) { }

	public void SetViewportSize(Vector2 sizeDelta) { }

	public void SetZoom(float zoom) { }

}

