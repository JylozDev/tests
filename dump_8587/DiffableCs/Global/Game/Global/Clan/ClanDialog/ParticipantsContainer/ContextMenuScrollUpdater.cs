namespace Game.Global.Clan.ClanDialog.ParticipantsContainer;

public class ContextMenuScrollUpdater : IUpdater
{
	private readonly ClanDialogModel _clanDialogModel; //Field offset: 0x10
	private readonly ScrollRect _scrollRect; //Field offset: 0x18
	private bool _wasScrolled; //Field offset: 0x20

	public ContextMenuScrollUpdater(ClanDialogModel clanDialogModel, ScrollRect scrollRect) { }

	public override void Update() { }

}

