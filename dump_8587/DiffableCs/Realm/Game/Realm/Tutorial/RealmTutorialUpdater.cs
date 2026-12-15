namespace Game.Realm.Tutorial;

public class RealmTutorialUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly RealmModel _realmModel; //Field offset: 0x18
	private readonly IRoomConnection _regionUserConnection; //Field offset: 0x20
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x28
	private readonly QuestTutorialView _questTutorialView; //Field offset: 0x30
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x38
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x40
	private IUpdater[] _updaters; //Field offset: 0x48
	private bool _isInitialized; //Field offset: 0x50

	public RealmTutorialUpdater(GlobalModel globalModel, RealmModel realmModel, IRoomConnection regionUserConnection, GlobalScreenContent globalScreenContent, QuestTutorialView questTutorialView, GlobalLocalizationKeys globalLocalizationKeys, IRegisterDisposable registerDisposable) { }

	private void InitializeStep() { }

	public override void Update() { }

}

