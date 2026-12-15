namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsEmblemDialogUpdater : IUpdater
{
	private readonly ClanSettingsDialogModel _dialogModel; //Field offset: 0x10
	private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions; //Field offset: 0x18
	private readonly ClanEmblemView _emblemView; //Field offset: 0x20
	private int _emblemIndex; //Field offset: 0x28

	public ClanSettingsEmblemDialogUpdater(ClanSettingsDialogModel dialogModel, ClanEmblemViewDescriptions clanEmblemViewDescriptions, ClanEmblemView emblemView) { }

	public override void Update() { }

}

