namespace Game.Global.BattlePass;

public class BattlePassRewardPreviewModelUpdater : IUpdater
{
	private const string _cryptoCoinsId = "battlePassCryptoCoins"; //Field offset: 0x0
	private const string _inventoryItemId = "battlePassInventoryItem"; //Field offset: 0x0
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x20
	private readonly SkinCenterShopPackPreviewModel _previewModel; //Field offset: 0x28
	private readonly SkinCenterTemporaryModel _temporaryModel; //Field offset: 0x30
	private bool _wasActive; //Field offset: 0x38
	private Nullable<BattlePassRewardId> _lastReward; //Field offset: 0x3C

	public BattlePassRewardPreviewModelUpdater(SkinCenterDialogModel dialogModel, INow now, GlobalScreenContent globalScreenContent) { }

	private void AddCharacterItem(CharacterTabDescription characterTab, string id, string oppositeSexId) { }

	private void AddItem(SkinCenterTab itemTab, string id, ITemporaryIdentified ownershipModel) { }

	private void AddPremiumReward(BattlePassPremiumRewardDescription reward) { }

	private void DressOppositeSexBeforeSwitch(CharacterTabDescription sexCharacterTab, string oppositeSexId) { }

	private CharacterTabDescription GetPreviewCharacterTab(CharacterTabDescription characterTab, string id) { }

	public override void Update() { }

}

