namespace Game.Global.Clan;

public class ClanCardInfoUpdater : IUpdater
{
	private readonly ClanCardInfoView _view; //Field offset: 0x10
	private readonly ClanModel _clanModel; //Field offset: 0x18
	private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions; //Field offset: 0x20

	public ClanCardInfoUpdater(ClanCardInfoView view, ClanModel clanModel, ClanEmblemViewDescriptions clanEmblemViewDescriptions) { }

	public override void Update() { }

}

