namespace Game.Battle.Entities.Player.Updaters;

public class PlayerShaderGlobalPositionUpdater : IUpdater
{
	private static readonly int PlayerCharacterPositionWs; //Field offset: 0x0
	private readonly IMovementModel _model; //Field offset: 0x10

	private static PlayerShaderGlobalPositionUpdater() { }

	public PlayerShaderGlobalPositionUpdater(IMovementModel model) { }

	public override void Update() { }

}

