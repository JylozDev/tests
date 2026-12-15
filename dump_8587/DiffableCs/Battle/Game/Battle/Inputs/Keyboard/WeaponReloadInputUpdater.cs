namespace Game.Battle.Inputs.Keyboard;

public class WeaponReloadInputUpdater : IUpdater
{
	private readonly InputAction _action; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly ShotInputLockModel _shotInputLockModel; //Field offset: 0x30

	public WeaponReloadInputUpdater(BattleModel battleModel, InputAction action) { }

	public override void Update() { }

}

