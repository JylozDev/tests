namespace Game.Realm.Sectors;

public class RealmCell
{
	[SerializeField]
	public Vector2Int WorldCoords; //Field offset: 0x10
	[SerializeField]
	public Vector3 WorldPosition; //Field offset: 0x18
	[SerializeField]
	public Int32[] Verticles; //Field offset: 0x28
	[SerializeField]
	public int SettlementIndex; //Field offset: 0x30
	[SerializeField]
	public RealmCellView RealmCellView; //Field offset: 0x38
	[SerializeField]
	public RealmPopulationView RealmPopulationView; //Field offset: 0x40
	[SerializeField]
	public bool IsBurned; //Field offset: 0x48

	public RealmCell() { }

}

