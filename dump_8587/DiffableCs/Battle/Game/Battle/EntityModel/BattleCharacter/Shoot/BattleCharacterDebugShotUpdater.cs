namespace Game.Battle.EntityModel.BattleCharacter.Shoot;

public class BattleCharacterDebugShotUpdater : IUpdater
{
	private readonly TimeModel _time; //Field offset: 0x10
	private readonly IWeaponModel _weaponModel; //Field offset: 0x18
	private readonly ShotArgsModel _shotArgsModel; //Field offset: 0x20
	private readonly FireModel _fireModel; //Field offset: 0x28
	private long _lastShotTickIndex; //Field offset: 0x30

	public BattleCharacterDebugShotUpdater(TimeModel time, IWeaponModel weaponModel, ShotArgsModel shotArgsModel, FireModel fireModel) { }

	public override void Update() { }

}

