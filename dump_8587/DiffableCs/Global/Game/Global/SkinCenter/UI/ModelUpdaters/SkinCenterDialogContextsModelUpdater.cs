namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterDialogContextsModelUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"index", "context"})]
		public static Comparison<ValueTuple`2<Int32, ISkinCenterItemContext>> <>9__19_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <SortContexts>b__19_0(ValueTuple<Int32, ISkinCenterItemContext> c1, ValueTuple<Int32, ISkinCenterItemContext> c2) { }

	}

	private const string _cryptoCoinsIdPrefix = "cryptoCoins_"; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x20
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x28
	private readonly SkinCenterCellSizesViewDescription _cellSizesViewDescription; //Field offset: 0x30
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears; //Field offset: 0x38
	private readonly AchievementsModel _achievementsModel; //Field offset: 0x40
	private readonly DebtPaidByClientModel _debtPaidModel; //Field offset: 0x48
	private readonly SkinCenterShopPacksModel _shopPacksModel; //Field offset: 0x50
	private readonly INow _now; //Field offset: 0x58
	private SkinCenterTab _lastTab; //Field offset: 0x60
	private CharacterSexDescription _lastSex; //Field offset: 0x68
	private CharacterSexDescription _lastPreviewSex; //Field offset: 0x70
	private int _lastShopPacksLoadVersion; //Field offset: 0x78
	private string _firstShopPackItemId; //Field offset: 0x80
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"index", "context"})]
	private readonly List<ValueTuple`2<Int32, ISkinCenterItemContext>> _listToSort; //Field offset: 0x88

	public SkinCenterDialogContextsModelUpdater(GlobalModel globalModel, SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, GlobalScreenContent globalScreenContent, SkinCenterCellSizesViewDescription cellSizesViewDescription, IImprisonmentYearsReadonlyModel imprisonmentYears, AchievementsModel achievementsModel, DebtPaidByClientModel debtPaidModel, SkinCenterShopPacksModel shopPacksModel, INow now) { }

	private void AddCarGroup() { }

	private void AddCarShopPackItemContext(ShopPackItemDescription item) { }

	private void AddCharacterGroups() { }

	private void AddCharacterShopPackItemContext(CharacterTabDescription characterTab, string cellId) { }

	private void AddColorContexts(CharacterColorTabDescription primaryColor, List<ISkinCenterColorContext> colorsContextList) { }

	private void AddCryptoCoinsShopPackItemContext(ShopPackItemDescription item, int index) { }

	private void AddEmotionGroup() { }

	private void AddEmotionShopPackItemContext(ShopPackItemDescription item) { }

	private void AddHelicopterGroup() { }

	private void AddHelicopterShopPackItemContext(ShopPackItemDescription item) { }

	private void AddShopPackItemContext(ShopPackItemDescription item) { }

	private void AddShopPackItemContext(SkinCenterTab itemTab, string id, ITemporaryIdentified ownershipModel, ISkinCenterCellViewDescription cell, CellDescription cellDescription) { }

	private void AddWeaponGroup() { }

	private void AddWeaponShopPackItemContext(ShopPackItemDescription item) { }

	private bool CanDisplay(ITemporaryIdentified model, string id, out bool needPack, out bool needBattlePass) { }

	private string GetRequestedShopPackItemId(SkinCenterShopPackPreviewModel previewModel, string requestedId) { }

	private string GetSelectedShopPackItemId(SkinCenterShopPackPreviewModel previewModel, string selectedId, SkinCenterTab selectedItemTab) { }

	private bool NeedDebt(ISkinCenterCellViewDescription cell) { }

	private void SortContexts() { }

	private bool TryGetSexCharacterTab(CharacterTabDescription characterTab, string id, CharacterSexDescription sex, out CharacterTabDescription sexCharacterTab) { }

	public override void Update() { }

	private void UpdateByCarTab(CarSlotDescription carSlot) { }

	private void UpdateByCharacterTab(CharacterTabDescription characterTab) { }

	private void UpdateByEmotionTab(EmotionSlotDescription emotionSlot) { }

	private void UpdateByHelicopterTab(HelicopterSlotDescription helicopterSlot) { }

	private void UpdateByNavigationTab(SkinCenterNavigationTabs navigationTab) { }

	private void UpdateByPackPreviewTab(ShopPackDescription description, bool keepSelectedItem) { }

	private void UpdateByWeaponTab(WeaponBaseDescription weaponBaseDescription) { }

}

