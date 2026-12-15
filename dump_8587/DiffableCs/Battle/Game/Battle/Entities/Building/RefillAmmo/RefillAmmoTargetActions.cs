namespace Game.Battle.Entities.Building.RefillAmmo;

public class RefillAmmoTargetActions
{
	private readonly int _copEquipBoxEntityId; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	[CompilerGenerated]
	private readonly TargetAction <RefillAmmo>k__BackingField; //Field offset: 0x40

	public TargetAction RefillAmmo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RefillAmmoTargetActions(int copEquipBoxEntityId, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, TargetPriorityViewDescription targetPriorityViewDescription, LocalizationKeys localizationKeys, BattleModel battleModel) { }

	[CompilerGenerated]
	public TargetAction get_RefillAmmo() { }

	private void RefillAmmoAction() { }

	private void UnavailableAction(LocalizedString localizedString, PersonalNotificationActionIds id = 0) { }

}

