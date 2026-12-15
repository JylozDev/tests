namespace Game.Battle.Entities.HubTrader;

[IsReadOnly]
public struct LocationHubTraderViewModel
{
	public readonly LocationHubTraderView LocationHubTraderView; //Field offset: 0x0
	public readonly int LaptopEntityId; //Field offset: 0x8
	public readonly int LaundererEntityId; //Field offset: 0xC

	public LocationHubTraderViewModel(LocationHubTraderView locationHubTraderView, int laptopEntityId, int laundererEntityId) { }

}

