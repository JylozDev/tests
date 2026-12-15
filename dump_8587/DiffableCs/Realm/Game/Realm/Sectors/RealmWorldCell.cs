namespace Game.Realm.Sectors;

public class RealmWorldCell
{
	[SerializeField]
	public Vector2Int Coords; //Field offset: 0x10
	[SerializeField]
	public Int32[] NearestSectors; //Field offset: 0x18
	[SerializeField]
	public Int32[] NearestLocations; //Field offset: 0x20

	public RealmWorldCell() { }

}

