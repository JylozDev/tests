namespace Game.Realm.MainMenu;

public class RealmResidenceUpdater : IUpdater
{
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18

	public RealmResidenceUpdater(PlayerPrefsModel playerPrefsModel, INow now) { }

	public override void Update() { }

}

