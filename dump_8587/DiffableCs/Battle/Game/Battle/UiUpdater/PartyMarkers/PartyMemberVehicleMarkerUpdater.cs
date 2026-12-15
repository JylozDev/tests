namespace Game.Battle.UiUpdater.PartyMarkers;

public class PartyMemberVehicleMarkerUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public PartyMemberModel partyMemberModel; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal UserColorType <CreateMarker>b__0() { }

	}

	private readonly PartyMemberSlotDescription _partyMemberSlotDescription; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x20
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x28
	private readonly PartyModel _partyModel; //Field offset: 0x30
	private VehicleMapMarkerModel _markerModel; //Field offset: 0x38
	private bool _canDrawMarker; //Field offset: 0x40
	private VehicleTypeDescription _vehicleType; //Field offset: 0x48

	public PartyMemberVehicleMarkerUpdater(PartyMemberSlotDescription partyMemberSlotDescription, IBattleEntitiesModel battleEntitiesModel, PublicIdModel publicIdModel, PartyModel partyModel, MapMarkersModel mapMarkersModel, IRegisterDisposable registerDisposable) { }

	private bool CanDrawMarker(PartyMemberModel partyMemberModel, PartyVehicleData partyVehicleData) { }

	private void Clear() { }

	private void CreateMarker(PartyMemberModel partyMemberModel, bool isPlayer, VehicleTypeDescription vehicleType) { }

	private bool TryGetPartyMember(out PartyMemberModel partyMemberModel, out bool isPlayer) { }

	public override void Update() { }

}

