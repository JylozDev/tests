namespace Game.Global.Clan.ClanSearch;

public class ClanSearchDialogCardViewUpdater : IUpdater
{
	private readonly ClanSearchDialogModel _dialogModel; //Field offset: 0x10
	private readonly ClanSearchDialogView _dialogView; //Field offset: 0x18
	private readonly ClanEmblemViewDescriptions _emblemViewDescriptions; //Field offset: 0x20

	public ClanSearchDialogCardViewUpdater(ClanSearchDialogModel dialogModel, ClanSearchDialogView dialogView, ClanEmblemViewDescriptions clanEmblemViewDescriptions) { }

	public override void Update() { }

}

