namespace Game.Battle.EntityModel.Player;

public class PlayerShotUiAimUpdater : IUpdater
{
	private readonly CharacterFireModel _fireModel; //Field offset: 0x10
	private readonly AimPointerView _view; //Field offset: 0x18
	private readonly WeaponSpreadArgsModel _spreadArgsModel; //Field offset: 0x20
	private readonly InBattleSettingsModel _inBattleSettingsModel; //Field offset: 0x28

	public PlayerShotUiAimUpdater(CharacterFireModel fireModel, AimPointerView view, WeaponSpreadArgsModel spreadArgsModel, InBattleSettingsModel inBattleSettingsModel) { }

	public override void Update() { }

}

