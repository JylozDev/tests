namespace Models.Models.RoleDeathStreaks;

public class RoleDeathStreaksModel
{
	private readonly Dictionary<PlayerRoleDescription, DeathStreakModel> _models; //Field offset: 0x10

	public RoleDeathStreaksModel() { }

	public DeathStreakModel GetDeathStreak(PlayerRoleDescription role) { }

}

