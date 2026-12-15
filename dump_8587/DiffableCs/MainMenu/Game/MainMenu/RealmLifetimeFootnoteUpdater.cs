namespace Game.MainMenu;

public class RealmLifetimeFootnoteUpdater : IUpdater
{
	private readonly TextLabel<Int64> _realmTimerFootnote; //Field offset: 0x10
	private readonly Graphic _realmFootnoteView; //Field offset: 0x18
	private readonly RegionUserRealmModel _realmModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly Predicate<IScreenModel> _isClosed; //Field offset: 0x30
	private readonly IScreenModel[] _ignoredScreens; //Field offset: 0x38
	private bool _wasActive; //Field offset: 0x40

	public RealmLifetimeFootnoteUpdater(TextLabel<Int64> realmTimerFootnote, Graphic realmFootnoteView, GlobalModel globalModel, MainMenuModel mainMenuModel) { }

	private bool IsActive() { }

	private bool IsClosed(IScreenModel screen) { }

	public override void Update() { }

}

