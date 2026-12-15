namespace Game.Global.Clan.ClanSearch;

public class ClanSearchDialogSelectedCardUpdater : IUpdater
{
	private readonly ClanSearchDialogModel _dialogModel; //Field offset: 0x10
	private readonly ClanSearchDialogView _dialogView; //Field offset: 0x18
	private string _needSelectClanId; //Field offset: 0x20
	private bool _cardHided; //Field offset: 0x28

	public ClanSearchDialogSelectedCardUpdater(ClanSearchDialogModel dialogModel, ClanSearchDialogView dialogView) { }

	public override void Update() { }

}

