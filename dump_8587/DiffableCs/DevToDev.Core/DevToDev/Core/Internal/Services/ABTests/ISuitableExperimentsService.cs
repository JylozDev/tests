namespace DevToDev.Core.Internal.Services.ABTests;

internal interface ISuitableExperimentsService
{

	public ABTestsAudienceStateEntity AudienceState
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void AddSuitableExperiments(Int64[] suitableExperimentIds) { }

	public void ClearTemporaryProcessedExperiments() { }

	public ABTestsAudienceStateEntity get_AudienceState() { }

	public Int64[] GetSuitableExperiments() { }

	public bool HasLocalExperiments() { }

	public void MarkAsProcessed(Int64[] experimentIds) { }

	public void RemoveAudienceCheckMarks() { }

	public void ResetAudienceState() { }

	public Int64[] SearchSuitableExperiments(EventEntry eventEntry) { }

	public void set_AudienceState(ABTestsAudienceStateEntity value) { }

	public void UpdateActiveAudienceState(AudienceLocalData localData, PeopleEventEntity peopleData, UserDataJson backendUserData) { }

}

