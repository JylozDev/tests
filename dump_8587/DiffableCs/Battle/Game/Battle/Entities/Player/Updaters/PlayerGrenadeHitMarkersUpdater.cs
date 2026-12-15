namespace Game.Battle.Entities.Player.Updaters;

public class PlayerGrenadeHitMarkersUpdater : IUpdater
{
	private readonly PlayerClientModel _clientModel; //Field offset: 0x10
	private readonly DamageModel _serverDamageModel; //Field offset: 0x18
	private long _lastDamageTickIndex; //Field offset: 0x20

	public PlayerGrenadeHitMarkersUpdater(PlayerClientModel clientModel, DamageModel serverDamageModel) { }

	public override void Update() { }

}

