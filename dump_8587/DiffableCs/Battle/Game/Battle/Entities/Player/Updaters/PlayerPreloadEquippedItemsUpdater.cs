namespace Game.Battle.Entities.Player.Updaters;

public class PlayerPreloadEquippedItemsUpdater : IUpdater
{
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x10
	private readonly IEquipSlotsModel _equipSlotsModel; //Field offset: 0x18
	private readonly WeaponSkinsModel _weaponSkinsModel; //Field offset: 0x20
	private readonly BattleWeaponSkinViewDescriptions _skinViewDescriptions; //Field offset: 0x28
	private BattleWeaponSkinModificationDescription _weapon0; //Field offset: 0x30
	private BattleWeaponSkinModificationDescription _weapon1; //Field offset: 0x38

	public PlayerPreloadEquippedItemsUpdater(ScopesLoadingModel scopesLoadingModel, IEquipSlotsModel equipSlotsModel, WeaponSkinsModel weaponSkinsModel, BattleWeaponSkinViewDescriptions skinViewDescriptions, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	private BattleWeaponSkinModificationDescription GetWeapon(EquipSlotDescription equipSlot) { }

	private void Load(BattleWeaponSkinModificationDescription skin) { }

	private void ResolveWeapon(EquipSlotDescription equipSlotDescription, ref BattleWeaponSkinModificationDescription currentSkin) { }

	private void Unload(BattleWeaponSkinModificationDescription skin) { }

	public override void Update() { }

}

