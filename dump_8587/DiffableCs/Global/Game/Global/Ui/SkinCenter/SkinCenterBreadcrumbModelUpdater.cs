namespace Game.Global.UI.SkinCenter;

public class SkinCenterBreadcrumbModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18
	private SkinCenterTab _lastTab; //Field offset: 0x20

	public SkinCenterBreadcrumbModelUpdater(SkinCenterDialogModel dialogModel, GlobalScreenContent globalScreenContent) { }

	private CharacterColorTabDescription GetColorTab(CharacterWithColor characterColor) { }

	private LocalizedString GetNavigationTabTitle(SkinCenterNavigationTabs navigationTab) { }

	private LocalizedString GetTabTitle(SkinCenterTab tab) { }

	private void OnBattlePassRewardsTab() { }

	private void OnCarTab(CarSlotDescription carSlotDescription) { }

	private void OnCharacterColorTab(CharacterTabDescription characterTab, CharacterColorTabDescription colorTab) { }

	private void OnCharacterTab(CharacterTabDescription character) { }

	private void OnEmotionTab(EmotionSlotDescription emotionSlotDescription) { }

	private void OnHelicopterTab(HelicopterSlotDescription helicopterSlotDescription) { }

	private void OnNavigationTab() { }

	private void OnPackTab(ShopPackDescription shopPackDescription, SkinCenterTab previousTab) { }

	private void OnWeaponTab(WeaponBaseDescription weaponBaseDescription) { }

	public override void Update() { }

}

