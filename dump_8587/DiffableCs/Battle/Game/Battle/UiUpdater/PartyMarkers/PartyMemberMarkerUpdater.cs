namespace Game.Battle.UiUpdater.PartyMarkers;

public class PartyMemberMarkerUpdater : IUpdater
{
	private readonly PartyMemberSlotDescription _partyMemberSlotDescription; //Field offset: 0x10
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x18
	private readonly PartyModel _partyModel; //Field offset: 0x20
	private readonly PartyMemberModel _partyMember; //Field offset: 0x28
	private IMapMarkerModel _mapMarkerModel; //Field offset: 0x30
	private bool _isKnockout; //Field offset: 0x38
	private bool _isArrest; //Field offset: 0x39
	private bool _isHandsUp; //Field offset: 0x3A
	private bool _isActive; //Field offset: 0x3B
	private bool _isInVehicle; //Field offset: 0x3C

	public PartyMemberMarkerUpdater(PartyMemberSlotDescription partyMemberSlotDescription, PartyModel partyModel, MapMarkersModel mapMarkersModel, IRegisterDisposable registerDisposable) { }

	private void RemoveMarker() { }

	private void SetDefault() { }

	public override void Update() { }

}

