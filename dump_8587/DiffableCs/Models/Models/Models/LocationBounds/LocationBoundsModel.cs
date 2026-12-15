namespace Models.Models.LocationBounds;

public class LocationBoundsModel
{
	private readonly int _minX; //Field offset: 0x10
	private readonly int _maxX; //Field offset: 0x14
	private readonly int _minY; //Field offset: 0x18
	private readonly int _maxY; //Field offset: 0x1C
	private readonly int _minZ; //Field offset: 0x20
	private readonly int _maxZ; //Field offset: 0x24

	public int MaxX
	{
		 get { } //Length: 4
	}

	public int MaxY
	{
		 get { } //Length: 4
	}

	public int MaxZ
	{
		 get { } //Length: 4
	}

	public int MinX
	{
		 get { } //Length: 95
	}

	public int MinY
	{
		 get { } //Length: 4
	}

	public int MinZ
	{
		 get { } //Length: 4
	}

	public LocationBoundsModel(LocationSpatialDescription locationSpatialProperties) { }

	private int Get(int min, int max, float value) { }

	public int get_MaxX() { }

	public int get_MaxY() { }

	public int get_MaxZ() { }

	public int get_MinX() { }

	public int get_MinY() { }

	public int get_MinZ() { }

	public int GetX(float value) { }

	public int GetY(float value) { }

	public int GetZ(float value) { }

}

