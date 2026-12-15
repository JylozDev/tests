namespace Game.Battle.Entities.Player.Updaters;

public class AimPointerKillIconTimerUpdater : IUpdater
{
	private readonly IPrimitiveModel<Int32> _lastKillTick; //Field offset: 0x10
	private readonly KillOtherCharacterModel _killOtherCharacterModel; //Field offset: 0x18
	private long _oldValue; //Field offset: 0x20

	public AimPointerKillIconTimerUpdater(IPrimitiveModel<Int32> lastKillTick, KillOtherCharacterModel killOtherCharacterModel) { }

	public override void Update() { }

}

