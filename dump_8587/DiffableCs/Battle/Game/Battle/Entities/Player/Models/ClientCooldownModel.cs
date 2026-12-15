namespace Game.Battle.Entities.Player.Models;

public class ClientCooldownModel
{
	private readonly ISetNow _now; //Field offset: 0x10
	private long _cooldownOverTs; //Field offset: 0x18

	public ClientCooldownModel(ISetNow now) { }

	public bool InProcess() { }

	public void SetDuration(long duration) { }

}

