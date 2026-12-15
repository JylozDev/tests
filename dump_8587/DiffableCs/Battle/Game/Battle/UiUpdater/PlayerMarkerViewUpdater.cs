namespace Game.Battle.UiUpdater;

public class PlayerMarkerViewUpdater : IUpdater
{
	private readonly PlayerClientModel _clientModel; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x20
	private bool _hasParty; //Field offset: 0x28
	private IMapMarkerModel _mapMarkerModel; //Field offset: 0x30

	public PlayerMarkerViewUpdater(PlayerClientModel clientModel, PartyModel partyModel, MapMarkersModel mapMarkersModel, IRegisterDisposable registerDisposable) { }

	private void AddPlayerMarker(bool hasParty) { }

	private void Dispose() { }

	private bool HasParty() { }

	public override void Update() { }

}

