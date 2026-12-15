namespace Game;

public class BuiltInModel
{
	public readonly EndGameModel EndGameModel; //Field offset: 0x10
	public readonly CursorLockModel CursorLockModel; //Field offset: 0x18
	public readonly LinkedList<IInputHandler> InputHandlers; //Field offset: 0x20
	public readonly NetworkConfig NetworkConfig; //Field offset: 0x28
	public readonly ProxyAddressesModel ProxyAddressesModel; //Field offset: 0x30
	public readonly DeviceModel DeviceModel; //Field offset: 0x38
	public readonly InputActions InputActions; //Field offset: 0x40
	public readonly StartLoadingModel StartLoadingModel; //Field offset: 0x48
	public readonly LoadingModel LoadingModel; //Field offset: 0x50
	public readonly MaintenanceScreenModel MaintenanceScreenModel; //Field offset: 0x58
	public readonly NetworkStatusModel NetworkStatusModel; //Field offset: 0x60
	public readonly EosGlobalModel EosGlobalModel; //Field offset: 0x68
	public readonly AnalyticsGlobalModel AnalyticsGlobalModel; //Field offset: 0x70
	[CompilerGenerated]
	private RegionUserBattleRoomModel <BattleRoomModel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private IImprisonmentYearsReadonlyModel <ImprisonmentYearsModel>k__BackingField; //Field offset: 0x80

	public RegionUserBattleRoomModel BattleRoomModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IImprisonmentYearsReadonlyModel ImprisonmentYearsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public BuiltInModel(EosGlobalModel eosGlobalModel, AnalyticsGlobalModel analyticsGlobalModel) { }

	[CompilerGenerated]
	public RegionUserBattleRoomModel get_BattleRoomModel() { }

	[CompilerGenerated]
	public IImprisonmentYearsReadonlyModel get_ImprisonmentYearsModel() { }

	[CompilerGenerated]
	public void set_BattleRoomModel(RegionUserBattleRoomModel value) { }

	[CompilerGenerated]
	public void set_ImprisonmentYearsModel(IImprisonmentYearsReadonlyModel value) { }

}

