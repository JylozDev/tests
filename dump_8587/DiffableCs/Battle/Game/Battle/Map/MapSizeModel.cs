namespace Game.Battle.Map;

public class MapSizeModel
{
	private readonly LocationBorderExitDescription _locationBorderExitDescription; //Field offset: 0x10
	private readonly Vector2 _size; //Field offset: 0x18
	private readonly Vector2 _centerOffset; //Field offset: 0x20
	private readonly Vector2 _centerPosition; //Field offset: 0x28

	public Vector2 Size
	{
		 get { } //Length: 19
	}

	public MapSizeModel(LocationBorderExitDescription locationBorderExitDescription) { }

	public Vector2 get_Size() { }

	public Vector2 GetContentPositionToWorld(Vector2 value) { }

	public float GetCoverZoom(Vector2 containerSize, Vector2 visualMargin) { }

	public Vector2 GetNormalizeContentPositionToWorld(Vector2 normalizedPosition) { }

	public Vector2 GetWorldToNormalizeContentPosition(Vector2 worldPosition) { }

	public bool IsInBounds(Vector2 worldPos) { }

}

