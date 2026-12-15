namespace DevToDev.Core.Internal.Backends;

internal interface IBackend
{

	public Task<BaseResponse> RequestABTestConfig(string appKey, Identifiers identifiers, Versions versions, BackendUserCard userCard) { }

	public Task<BaseResponse> RequestABTestsInvolvedExperiments(string appKey, Identifiers identifiers, ABTestsSuitableExperiment[] suitableExperiments) { }

	public Task<BaseCertificateResponse> RequestCertificate(string certificateId) { }

	public Task<BaseConfig> RequestConfig(string appKey, Identifiers identifiers, Versions versions) { }

	public Task<BaseResponse> RequestIdentification(string appKey, int attempt, Identifiers identifiers) { }

	public Task<BaseReceiptValidationResponse> RequestReceiptValidation(string receipt, string certificate, string applicationId, string deviceId) { }

	public Task<BaseReportResult> SendReport(string appKey, Identifiers identifiers, Package package) { }

}

