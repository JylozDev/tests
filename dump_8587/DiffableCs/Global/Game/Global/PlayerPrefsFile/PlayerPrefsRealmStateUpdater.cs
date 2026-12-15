namespace Game.Global.PlayerPrefsFile;

public class PlayerPrefsRealmStateUpdater : IUpdater
{
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x10
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x18
	private readonly ISerializedModel _playerPrefsSerialized; //Field offset: 0x20
	private bool _isRealmLoaded; //Field offset: 0x28

	public PlayerPrefsRealmStateUpdater(RegionUserModel regionUserModel, PlayerPrefsModel playerPrefsModel) { }

	public override void Update() { }

}

