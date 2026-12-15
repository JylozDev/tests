namespace Game.Global.Clan.ClanDialog;

public class ClanClearModelOnTabChangeUpdater : IUpdater
{
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x10
	private Nullable<ClanTabs> _tab; //Field offset: 0x18

	public ClanClearModelOnTabChangeUpdater(ClanDialogModel dialogModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

