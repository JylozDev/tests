namespace Game.Global.Clan.ClanSearch;

public class ClanSearchOnlyOpenedToggleUpdater : IUpdater
{
	private readonly ClanSearchDialogModel _dialogModel; //Field offset: 0x10
	private readonly ClanSearchDialogView _dialogView; //Field offset: 0x18

	public ClanSearchOnlyOpenedToggleUpdater(ClanSearchDialogModel dialogModel, ClanSearchDialogView dialogView) { }

	public override void Update() { }

}

