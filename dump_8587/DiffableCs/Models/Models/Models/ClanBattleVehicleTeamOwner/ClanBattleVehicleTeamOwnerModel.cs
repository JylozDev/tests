namespace Models.Models.ClanBattleVehicleTeamOwner;

public class ClanBattleVehicleTeamOwnerModel
{
	private readonly IPrimitiveData<ClanBattleTeamDescription> _dataTeamOwner; //Field offset: 0x10

	public ClanBattleTeamDescription TeamDescription
	{
		 get { } //Length: 181
	}

	public ClanBattleVehicleTeamOwnerModel(IPrimitiveData<ClanBattleTeamDescription> dataTeamOwner) { }

	public void Clear() { }

	public ClanBattleTeamDescription get_TeamDescription() { }

	public void SetTeam(ClanBattleTeamDescription team) { }

}

