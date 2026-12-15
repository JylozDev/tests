namespace Game.Global.Clan;

public class ClanMembersModelUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x18

	public ClanMembersModelUpdater(ClanModel clanModel, PublicIdModel publicIdModel) { }

	public override void Update() { }

}

