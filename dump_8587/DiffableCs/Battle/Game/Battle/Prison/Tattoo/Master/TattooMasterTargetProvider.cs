namespace Game.Battle.Prison.Tattoo.Master;

public class TattooMasterTargetProvider : TargetActionsProvider
{
	private readonly TattooMasterTargetActions _targetActions; //Field offset: 0x20
	private readonly TutorialModel _tutorialModel; //Field offset: 0x28
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x30

	public TattooMasterTargetProvider(TattooMasterTargetActions targetActions, TutorialModel tutorialModel, LocalizationKeys localizationKeys) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

