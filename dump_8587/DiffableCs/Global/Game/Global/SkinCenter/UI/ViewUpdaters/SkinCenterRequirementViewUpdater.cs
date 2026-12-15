namespace Game.Global.SkinCenter.UI.ViewUpdaters;

public class SkinCenterRequirementViewUpdater : IUpdater
{
	private readonly SkinCenterConfirmModel _confirmModel; //Field offset: 0x10
	private readonly SkinCenterDialogRequirementsView _requirementsView; //Field offset: 0x18

	public SkinCenterRequirementViewUpdater(SkinCenterConfirmModel confirmModel, SkinCenterDialogRequirementsView requirementsView) { }

	public override void Update() { }

}

