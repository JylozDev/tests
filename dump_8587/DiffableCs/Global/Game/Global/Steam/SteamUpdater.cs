namespace Game.Global.Steam;

public class SteamUpdater : IUpdater
{
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x10
	private readonly UserRegionModel _userRegionModel; //Field offset: 0x18
	private readonly RegionUserRealmModel _realmModel; //Field offset: 0x20
	private readonly ISteamAdapter _steamAdapter; //Field offset: 0x28
	private long _publicId; //Field offset: 0x30
	private string _region; //Field offset: 0x38
	private int _realmId; //Field offset: 0x40

	public SteamUpdater(GlobalModel globalModel) { }

	public override void Update() { }

	private void UpdatePublicId() { }

	private void UpdateRealm() { }

}

