namespace Models.Models.DeathStreak;

public class DeathStreakModel
{
	private readonly PlayerRoleDescription _role; //Field offset: 0x10
	private readonly int _maxRespawnCooldownIndex; //Field offset: 0x18
	private long _lastDeathTs; //Field offset: 0x20
	private int _deathStreakLength; //Field offset: 0x28

	public DeathStreakModel(PlayerRoleDescription role) { }

	public long GetRespawnCooldown() { }

	public void Inc(long ts) { }

}

