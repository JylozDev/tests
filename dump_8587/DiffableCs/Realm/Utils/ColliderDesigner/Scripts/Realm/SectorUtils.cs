namespace Utils.ColliderDesigner.Scripts.Realm;

public static class SectorUtils
{
	public const float OutlineUVOffset = 0,04; //Field offset: 0x0
	public const float CellSize = 0,585; //Field offset: 0x0
	public const float InnerRadiusScale = 0,86605; //Field offset: 0x0
	public const float OuterRadius = 0,585; //Field offset: 0x0
	public const float InnerRadius = 0,5066392; //Field offset: 0x0
	public static readonly Vector2 GridScale; //Field offset: 0x0

	private static SectorUtils() { }

	public static bool CheckCoordsOnGrid(int gridSizeX, int gridSizeZ, Vector2Int coords) { }

	public static int CoordsToIndex(int gridSizeX, Vector2Int coords) { }

	public static Vector3 CoordsToPosition(Vector2Int coords, float y = 0) { }

	public static Vector2Int GetNeighborCoords(Vector2Int coords, HexSides side) { }

	public static Vector2Int IndexToCoords(int gridSizeX, int index) { }

	public static Vector2Int PositionToCoords(Vector3 position) { }

}

