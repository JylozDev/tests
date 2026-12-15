namespace Game.Battle.Entities.Player.Updaters;

public class PlayerClearHitMarkersUpdater : IUpdater
{
	private readonly PlayerClientModel _clientModel; //Field offset: 0x10

	public PlayerClearHitMarkersUpdater(PlayerClientModel clientModel) { }

	public override void Update() { }

}

