namespace Game.Global.Clan.ClanShowdown;

public class ClanShowdownIconViewUpdater : IUpdater
{
	private const long _littleTimeLeft = 30000; //Field offset: 0x0
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly ClanShowdownIconUiView _view; //Field offset: 0x20
	private bool _isBlinking; //Field offset: 0x28

	public ClanShowdownIconViewUpdater(ClanModel clanModel, INow now, ClanShowdownIconUiView view) { }

	public override void Update() { }

}

