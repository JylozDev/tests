namespace Game.Global.Clan.PopupClan;

public class PopupClanDialogCooldownUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly PopupClanDialogView _dialogView; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly CoinsAccessModel _coinsAccessModel; //Field offset: 0x28
	private Nullable<Boolean> _isCreateCooldownOver; //Field offset: 0x30
	private Nullable<Boolean> _isCreateActive; //Field offset: 0x32
	private Nullable<Boolean> _isJoinActive; //Field offset: 0x34

	public PopupClanDialogCooldownUpdater(ClanModel clanModel, PopupClanDialogView dialogView, INow now, CoinsAccessModel coinsAccessModel) { }

	private bool CheckConditions() { }

	public override void Update() { }

}

