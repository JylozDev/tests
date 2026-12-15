namespace DevToDev.Core.Internal.Backends.Json;

internal interface IJsonParser
{

	public BaseCertificateResponse ParseCertificateResponse(Response response) { }

	public BaseConfig ParseConfigResponse(Response response) { }

	public BaseResponse ParseGenericResponse(Response response) { }

	public BaseResponse ParseIdentificationResponse(Response response) { }

	public BaseReceiptValidationResponse ParseReceiptValidationResponse(Response response) { }

	public BaseReportResult ParseReportResponse(Response response) { }

}

