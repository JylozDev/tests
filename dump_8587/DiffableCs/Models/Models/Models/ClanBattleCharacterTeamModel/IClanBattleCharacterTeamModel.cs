namespace Models.Models.ClanBattleCharacterTeamModel;

public interface IClanBattleCharacterTeamModel
{

	public bool TryGetTeam(int entityId, out ClanBattleTeamDescription teamDescription) { }

}

