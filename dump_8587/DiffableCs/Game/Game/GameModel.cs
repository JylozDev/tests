namespace Game;

public class GameModel : IDevelopGameModel
{
	private BattleModel _battleModel; //Field offset: 0x10
	private RealmModel _realmModel; //Field offset: 0x18
	[CompilerGenerated]
	private readonly UserTimeModel <UserTimeModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly UserTimeModel <RegionUserTimeModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly GlobalModel <GlobalModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly InitedModel <UserInitedModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly InitedModel <RegionUserInitedModel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly StartGameModel <StartGameModel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly LoadScreensModel <LoadScreensModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ConnectionState <ConnectionState>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ReconnectDialogModel <ReconnectDialogModel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly MobileConnectionDialogModel <MobileConnectionDialogModel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ReloadAddressablesDialogModel <ReloadAddressablesDialogModel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly HardwareWarningDialogModel <HardwareWarningDialogModel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly NetworkStatusModel <NetworkStatusModel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly ReceivedRequestsModel <UserReceivedRequestsModel>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly ReceivedRequestsModel <RegionUserReceivedRequestsModel>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private IData <UserData>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IData <RegionUserData>k__BackingField; //Field offset: 0xA0

	public override ConnectionState ConnectionState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private override BattleModel Game.IDevelopGameModel.BattleModel
	{
		private get { } //Length: 5
	}

	private override RealmModel Game.IDevelopGameModel.RealmModel
	{
		private get { } //Length: 5
	}

	public override GlobalModel GlobalModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HardwareWarningDialogModel HardwareWarningDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LoadScreensModel LoadScreensModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MobileConnectionDialogModel MobileConnectionDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override NetworkStatusModel NetworkStatusModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReconnectDialogModel ReconnectDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IData RegionUserData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override InitedModel RegionUserInitedModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReceivedRequestsModel RegionUserReceivedRequestsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UserTimeModel RegionUserTimeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReloadAddressablesDialogModel ReloadAddressablesDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StartGameModel StartGameModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private IData UserData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public InitedModel UserInitedModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReceivedRequestsModel UserReceivedRequestsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UserTimeModel UserTimeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GameModel(BuiltInModel builtInModel, INow now, UserClientData userData, RegionUserClientData regionUserData, RealmInfoModel realmInfoModel, IRealmInfoSourceModel realmInfoSourceModel, BuiltInScreenContent builtInScreenContent, InputActions inputActions, ISteamAdapter steamAdapter, IReadOnlyDictionary<String, IReadOnlyList`1<String>> regionUrls) { }

	private override BattleModel Game.IDevelopGameModel.get_BattleModel() { }

	private override RealmModel Game.IDevelopGameModel.get_RealmModel() { }

	[CompilerGenerated]
	public override ConnectionState get_ConnectionState() { }

	[CompilerGenerated]
	public override GlobalModel get_GlobalModel() { }

	[CompilerGenerated]
	public HardwareWarningDialogModel get_HardwareWarningDialogModel() { }

	[CompilerGenerated]
	public LoadScreensModel get_LoadScreensModel() { }

	[CompilerGenerated]
	public MobileConnectionDialogModel get_MobileConnectionDialogModel() { }

	[CompilerGenerated]
	public override NetworkStatusModel get_NetworkStatusModel() { }

	[CompilerGenerated]
	public ReconnectDialogModel get_ReconnectDialogModel() { }

	[CompilerGenerated]
	public override IData get_RegionUserData() { }

	[CompilerGenerated]
	public override InitedModel get_RegionUserInitedModel() { }

	[CompilerGenerated]
	public ReceivedRequestsModel get_RegionUserReceivedRequestsModel() { }

	[CompilerGenerated]
	public UserTimeModel get_RegionUserTimeModel() { }

	[CompilerGenerated]
	public ReloadAddressablesDialogModel get_ReloadAddressablesDialogModel() { }

	[CompilerGenerated]
	public StartGameModel get_StartGameModel() { }

	[CompilerGenerated]
	public IData get_UserData() { }

	[CompilerGenerated]
	public InitedModel get_UserInitedModel() { }

	[CompilerGenerated]
	public ReceivedRequestsModel get_UserReceivedRequestsModel() { }

	[CompilerGenerated]
	public UserTimeModel get_UserTimeModel() { }

	[CompilerGenerated]
	private void set_UserData(IData value) { }

	public void SetBattleModel(BattleModel battleModel) { }

	public void SetRealmModel(RealmModel realmModel) { }

}

