namespace Game.Global.Analytics;

public class AnalyticsGlobalUpdater : IUpdater
{
	private readonly AnalyticsGlobalModel _analyticsGlobalModel; //Field offset: 0x10
	private readonly AuthorizationInfo _authorizationInfo; //Field offset: 0x18
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel; //Field offset: 0x20
	private readonly IInitedModel _userInitedModel; //Field offset: 0x28
	private string _uid; //Field offset: 0x30
	private Nullable<Int32> _currentLevel; //Field offset: 0x38

	public AnalyticsGlobalUpdater(AnalyticsGlobalModel analyticsGlobalModel, AuthorizationInfo authorizationInfo, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, IInitedModel userInitedModel) { }

	public override void Update() { }

	private void UpdateCurrentLevel() { }

	private void UpdateUserId() { }

}

