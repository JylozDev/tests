namespace Game.Global.SkinCenter.UI.ModelUpdaters.ShopPacks;

public class SkinCenterShopPacksLoadModelUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <LoadShopPacks>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterShopPacksLoadModelUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IRoomConnection _roomConnection; //Field offset: 0x10
	private readonly RoomConnectionInfo _connectionInfo; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalLocalizationKeys _globalLocalization; //Field offset: 0x28
	private readonly SkinCenterShopPacksModel _skinCenterShopPacksModel; //Field offset: 0x30
	private readonly ShopPackOwnershipModel _shopPackOwnership; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private bool _inProcess; //Field offset: 0x48

	public SkinCenterShopPacksLoadModelUpdater(IRoomConnection roomConnection, RoomConnectionInfo connectionInfo, PersonalNotificationModel personalNotificationModel, GlobalLocalizationKeys globalLocalization, SkinCenterShopPacksModel skinCenterShopPacksModel, ShopPackOwnershipModel shopPackOwnership, INow now) { }

	private void AddFeaturedPacksInRotationOrder(List<ShopPackDescription> featuredPacks, long now) { }

	private void AddRegularPacks(List<ShopPackDescription> setPacks, List<ShopPackDescription> featuredPacks, long now, bool isPurchased) { }

	private ShopPackDescription GetDefaultSelectedPack() { }

	private static bool IsDisplayed(ShopPackDescription description, long now) { }

	[AsyncStateMachine(typeof(<LoadShopPacks>d__10))]
	private void LoadShopPacks() { }

	private static List<ShopPackDescription> ParsePacks(IReadOnlyList<IValue> ids) { }

	private static bool TryParseCurrentFeaturedOffer(IReadOnlyList<IValue> offer, out ShopPackDescription pack, out int cryptoCoinsPrice) { }

	private bool TryParseShopPacks(IValue response) { }

	public override void Update() { }

}

