namespace Game.Realm.Sectors;

public class RealmAdditionalSelection
{
	[SerializeField]
	public RealmSelectionCellView Selection; //Field offset: 0x10
	[SerializeField]
	public Vector2Int WorldCoords; //Field offset: 0x18

	public RealmAdditionalSelection() { }

}

