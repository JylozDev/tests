namespace Game.Battle.EntityModel.Container;

public class LocationStorageBoxView
{
	[SerializeField]
	public StorageBoxView View; //Field offset: 0x10
	[SerializeField]
	public int EntityId; //Field offset: 0x18

	public LocationStorageBoxView() { }

}

