namespace Game.Battle.Builder;

public static class BuilderSlotNotifications
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public PlayerPrefsModel playerPrefsModel; //Field offset: 0x10
		public Action acceptAction; //Field offset: 0x18
		public ModalDialogModel modalDialogModel; //Field offset: 0x20
		public ModalDialogBuilder builder; //Field offset: 0x28

		public <>c__DisplayClass0_0() { }

		internal void <TryShowModalOnMoveOrSwap>g__PrimaryButtonAction|0() { }

	}


	private static Text GetDescription(BuilderSlotModel slotModel, LocalizationKeys localizationKeys, bool isMove) { }

	public static bool IsBlocked(BuilderSlotModel slotModel, LocalizationKeys localizationKeys, long now, out LocalizedString notification) { }

	public static bool IsBlockedByObjectsInside(BuilderSlotModel slotModel, LocalizationKeys localizationKeys, long now, out LocalizedString notification) { }

	public static bool IsBlockedBySlotCooldown(BuilderSlotModel slotModel, LocalizationKeys localizationKeys, long now, out LocalizedString notification) { }

	public static bool TryShowModalOnMoveOrSwap(BuilderSlotModel slotModel, ModalDialogModel modalDialogModel, InputActions inputActions, LocalizationKeys localizationKeys, GlobalLocalizationKeys globalLocalization, PlayerPrefsModel playerPrefsModel, bool isMove, Action acceptAction) { }

}

