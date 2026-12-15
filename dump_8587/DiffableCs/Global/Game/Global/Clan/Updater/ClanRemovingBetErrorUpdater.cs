namespace Game.Global.Clan.Updater;

public class ClanRemovingBetErrorUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20

	public ClanRemovingBetErrorUpdater(GlobalModel globalModel) { }

	public override void Update() { }

}

