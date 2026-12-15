namespace Game.Global.RegionSwitch;

public class RegionSwitchConfirmButtonCooldownUpdater : IUpdater
{
	private readonly ModalDialogData _modalDialogData; //Field offset: 0x10
	private readonly UserRegionModel _userRegionModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public RegionSwitchConfirmButtonCooldownUpdater(ModalDialogData modalDialogData, UserRegionModel userRegionModel, INow now) { }

	public override void Update() { }

}

