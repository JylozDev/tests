namespace Game.Realm;

public class RealmViewEnableUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly RealmScreenView _realmScreenView; //Field offset: 0x18
	private bool _isEnabled; //Field offset: 0x20

	public RealmViewEnableUpdater(GlobalModel globalModel, RealmScreenView realmScreenView) { }

	private bool IsMainCameraEnabled() { }

	public override void Update() { }

}

