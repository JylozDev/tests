namespace Game.Battle.Entities.Building;

public class CopEquipCardViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public CopEquipCardViewUpdater <>4__this; //Field offset: 0x10
		public PointerButtonView view; //Field offset: 0x18
		public ITooltipContext context; //Field offset: 0x20

		public <>c__DisplayClass27_0() { }

		internal void <SetupTooltip>b__0() { }

	}

	private readonly CopEquipmentCardView _view; //Field offset: 0x10
	private CopPresetDescription _copPresetDescription; //Field offset: 0x18
	private readonly PointerButtonsItemModel _forTooltipModel; //Field offset: 0x20
	private readonly IComponentInstantiateContent<InventoryItemAmmoView> _ammoTemplate; //Field offset: 0x28
	private readonly IComponentInstantiateContent<SegmentedHealthBarView> _armorBarTemplate; //Field offset: 0x30
	private readonly IComponentInstantiateContent<InventoryItemCountView> _countTemplate; //Field offset: 0x38
	private readonly InventoryBadgesModel _inventoryBadgesModel; //Field offset: 0x40
	private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x48
	private readonly CarSkinViewDescriptions _carSkinViewDescriptions; //Field offset: 0x50
	private readonly HelicopterSkinViewDescriptions _helicopterSkinViewDescriptions; //Field offset: 0x58
	private readonly InventoryItemTypeViewDescriptions _inventoryItemTypeViewDescriptions; //Field offset: 0x60
	private readonly BattleCharacterModel _player; //Field offset: 0x68
	private readonly INow _now; //Field offset: 0x70
	private readonly long _realmStartTs; //Field offset: 0x78
	private readonly bool _isDefaultPreset; //Field offset: 0x80
	private readonly CopPresetViewDescriptions _copPresetViewDescriptions; //Field offset: 0x88
	private readonly PoliceBadgeViewDescriptions _policeBadgeViewDescriptions; //Field offset: 0x90
	private readonly TooltipModel _tooltipModel; //Field offset: 0x98
	private IRegisterDisposable _presetDisposable; //Field offset: 0xA0
	private SimpleTooltipContext _timerTooltipContext; //Field offset: 0xA8

	public CopEquipCardViewUpdater(CopEquipmentCardView view, CopPresetDescription copPresetDescription, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, PointerButtonsItemModel forTooltipModel, BattleModel battleModel, IComponentInstantiateContent<InventoryItemAmmoView> ammoTemplate, IComponentInstantiateContent<SegmentedHealthBarView> armorBarTemplate, IComponentInstantiateContent<InventoryItemCountView> countTemplate, IRegisterDisposable registerDisposable, InventoryBadgesModel inventoryBadgesModel, long realmStartTs) { }

	[CompilerGenerated]
	private void <.ctor>b__20_0() { }

	private bool CheckPrice(CopPresetDescription preset) { }

	private void RemoveTooltip(PointerButtonView view, ITooltipContext context) { }

	private void SetupCarSlot(InventoryItemView view, CarDescription item) { }

	private void SetupHelicopterSlot(InventoryItemView view, HelicopterDescription item) { }

	private void SetupPreset(CopPresetDescription copPresetDescription) { }

	private void SetupSlot(InventoryItemView view, InventoryItemDescription item, int amount) { }

	private void SetupTooltip(PointerButtonView view, ITooltipContext context) { }

	public override void Update() { }

	private void UpdateTimer(long now) { }

}

