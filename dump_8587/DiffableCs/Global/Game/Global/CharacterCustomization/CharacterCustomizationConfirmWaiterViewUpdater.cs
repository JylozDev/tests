namespace Game.Global.CharacterCustomization;

public class CharacterCustomizationConfirmWaiterViewUpdater : IUpdater
{
	private readonly SkinCenterConfirmModel _confirmModel; //Field offset: 0x10
	private readonly CharacterCustomizationDialogView _view; //Field offset: 0x18
	private bool _wasAwaiting; //Field offset: 0x20

	public CharacterCustomizationConfirmWaiterViewUpdater(SkinCenterConfirmModel confirmModel, CharacterCustomizationDialogView view) { }

	private void Apply(bool isAwaiting) { }

	private bool IsAwaiting() { }

	public override void Update() { }

}

