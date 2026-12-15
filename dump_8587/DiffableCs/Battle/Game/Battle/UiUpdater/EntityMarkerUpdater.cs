namespace Game.Battle.UiUpdater;

public class EntityMarkerUpdater : IUpdater
{
	private readonly IEntityMarkerModel _entityMarkerModel; //Field offset: 0x10
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x18
	private readonly MapMarkerType _mapMarkerType; //Field offset: 0x20
	private readonly PartyModel _partyModel; //Field offset: 0x28
	private bool _isVisible; //Field offset: 0x30
	private IMapMarkerModel _mapMarkerModel; //Field offset: 0x38
	private bool _hasParty; //Field offset: 0x40

	public EntityMarkerUpdater(IEntityMarkerModel entityMarkerModel, MapMarkersModel mapMarkersModel, IRegisterDisposable registerDisposable, MapMarkerType mapMarkerType, PartyModel partyModel) { }

	private void Dispose() { }

	public override void Update() { }

}

