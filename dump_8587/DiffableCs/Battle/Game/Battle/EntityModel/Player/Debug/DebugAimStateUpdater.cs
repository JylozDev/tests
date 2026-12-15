namespace Game.Battle.EntityModel.Player.Debug;

public class DebugAimStateUpdater : IUpdater
{
	private readonly BattleCharacterModel _model; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private float _previousProgress; //Field offset: 0x20

	public DebugAimStateUpdater(BattleCharacterModel model, TimeModel time) { }

	public override void Update() { }

}

