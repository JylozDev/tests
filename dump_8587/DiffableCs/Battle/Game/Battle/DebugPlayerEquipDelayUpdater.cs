namespace Game.Battle;

public class DebugPlayerEquipDelayUpdater : IUpdater
{
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18

	public DebugPlayerEquipDelayUpdater(BattleCharacterModel serverModel, TimeModel time) { }

	public override void Update() { }

}

