namespace Game.Global.Analytics.ClientEvents;

public class ClientEventsAnalyticsModel
{
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears; //Field offset: 0x10
	private readonly LoadingModel _loadingModel; //Field offset: 0x18
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x20
	private Dictionary<ValueTuple`2<ClientEventTag, ClientEventLabel>, ExpiringResourceModel> _antiSpam; //Field offset: 0x28

	public Dictionary<ValueTuple`2<ClientEventTag, ClientEventLabel>, ExpiringResourceModel> AntiSpam
	{
		 get { } //Length: 123
	}

	public int ImprisonmentYears
	{
		 get { } //Length: 70
	}

	public string Location
	{
		 get { } //Length: 402
	}

	public ClientEventsAnalyticsModel(IImprisonmentYearsReadonlyModel imprisonmentYears, LoadingModel loadingModel, RegionUserBattleRoomModel battleRoomModel) { }

	public Dictionary<ValueTuple`2<ClientEventTag, ClientEventLabel>, ExpiringResourceModel> get_AntiSpam() { }

	public int get_ImprisonmentYears() { }

	public string get_Location() { }

}

