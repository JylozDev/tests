namespace Game.Global;

public class SwitchRealmCommunityTitleUpdater : IUpdater
{
	private readonly SwitchRealmDialogModel _switchRealmDialog; //Field offset: 0x10
	private readonly RealmTypeViewDescriptions _realmTypeViewDescriptions; //Field offset: 0x18
	private readonly TextLabel<LocalizedString> _title; //Field offset: 0x20
	private RealmTypeDescription _realmType; //Field offset: 0x28

	public SwitchRealmCommunityTitleUpdater(SwitchRealmDialogModel switchRealmDialog, RealmTypeViewDescriptions realmTypeViewDescriptions, TextLabel<LocalizedString> title) { }

	public override void Update() { }

}

