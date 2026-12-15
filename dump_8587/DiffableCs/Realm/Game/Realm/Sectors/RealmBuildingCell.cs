namespace Game.Realm.Sectors;

public class RealmBuildingCell
{
	[SerializeField]
	public Vector2Int WorldCoords; //Field offset: 0x10
	[SerializeField]
	public RealmBuildingsMarkerView Building; //Field offset: 0x18
	[SerializeField]
	public bool IsBurned; //Field offset: 0x20
	[SerializeField]
	public Int32[] Verticles; //Field offset: 0x28
	[SerializeField]
	public IdentifiedProperty<SettlementBuildingDescription> Description; //Field offset: 0x30

	public RealmBuildingCell() { }

}

