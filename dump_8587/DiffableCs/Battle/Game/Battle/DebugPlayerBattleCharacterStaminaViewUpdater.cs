namespace Game.Battle;

public class DebugPlayerBattleCharacterStaminaViewUpdater : IUpdater
{
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private int _lastStaminaAmount; //Field offset: 0x20

	public DebugPlayerBattleCharacterStaminaViewUpdater(BattleCharacterModel serverModel, TimeModel time) { }

	public override void Update() { }

}

