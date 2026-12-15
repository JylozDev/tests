namespace DevToDev.Core.Internal.Services.ABTests;

internal interface IInvolvedExperimentsService
{

	public void ActivateExperimentMarker() { }

	public void CacheExperimentMarker(ABTestsExperimentMarkerEntity involvedExperiments) { }

	public void ClearExperimentMarker() { }

	public ABTestsExperimentMarkerEntity GetCacheExperimentMarker() { }

	public bool IsActiveExperimentStarted() { }

	public bool IsExperimentTesting(ABTestsExperimentMarkerEntity experimentMarker) { }

	public bool IsMarkedExperimentFound() { }

	public bool IsUserHasInvolvedGroup(UserEntry user) { }

	public void StartActiveExperiment() { }

	public void StopActiveExperiment() { }

	public ABTestsExperimentMarkerEntity TryLoadExperimentMarker() { }

}

