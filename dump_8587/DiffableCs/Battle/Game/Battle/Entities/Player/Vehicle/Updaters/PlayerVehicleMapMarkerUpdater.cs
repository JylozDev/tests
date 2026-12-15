namespace Game.Battle.Entities.Player.Vehicle.Updaters;

public class PlayerVehicleMapMarkerUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UserColorType> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal UserColorType <Update>b__8_0() { }

	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x20
	private readonly VehicleOwnersModel _ownersModel; //Field offset: 0x28
	private VehicleMapMarkerModel _markerModel; //Field offset: 0x30
	private bool _canDrawMarker; //Field offset: 0x38
	private VehicleTypeDescription _vehicleType; //Field offset: 0x40

	public PlayerVehicleMapMarkerUpdater(GlobalModel globalModel, BattleModel battleModel, IRegisterDisposable registerDisposable) { }

	private bool CanDrawMarker(PlayerEntityModel player) { }

	private void Clear() { }

	private bool IsPlayerInside(PlayerEntityModel player) { }

	public override void Update() { }

}

