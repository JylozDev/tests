namespace Game.Battle;

public class ClientClanBattleCharacterTeamModel : IClanBattleCharacterTeamModel
{
	private readonly ICharacterSlotsModel _characterSlotsModel; //Field offset: 0x10
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x18

	public ClientClanBattleCharacterTeamModel(ICharacterSlotsModel characterSlotsModel, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel) { }

	public override bool TryGetTeam(int entityId, out ClanBattleTeamDescription teamDescription) { }

}

