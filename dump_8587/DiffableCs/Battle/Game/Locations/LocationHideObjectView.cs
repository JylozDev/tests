namespace Game.Locations;

public class LocationHideObjectView
{
	[SerializeField]
	public string Id; //Field offset: 0x10
	[SerializeField]
	public int EntityId; //Field offset: 0x18
	[SerializeField]
	public HideObjectView View; //Field offset: 0x20

	public LocationHideObjectView() { }

}

