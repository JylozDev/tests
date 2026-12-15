namespace Game.Battle.EntityModel.Player;

public class PlayerShotUiUpdater : IUpdater
{
	private readonly HitMarkerModel _hitMarkerModel; //Field offset: 0x10
	private readonly AimPointerView _aimPointerView; //Field offset: 0x18
	private readonly WeaponSpreadArgsModel _spreadArgsModel; //Field offset: 0x20

	public PlayerShotUiUpdater(HitMarkerModel hitMarkerModel, AimPointerView aimPointerView, WeaponSpreadArgsModel spreadArgsModel) { }

	public override void Update() { }

}

