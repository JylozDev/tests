namespace Game.Battle;

public class DisableBattleCameraUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleScreenView _battleScreenView; //Field offset: 0x20
	private bool _isEnabled; //Field offset: 0x28

	public DisableBattleCameraUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenView battleScreenView) { }

	public override void Update() { }

}

