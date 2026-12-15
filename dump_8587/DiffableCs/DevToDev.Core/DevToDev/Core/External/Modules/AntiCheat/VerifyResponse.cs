namespace DevToDev.Core.External.Modules.AntiCheat;

internal class VerifyResponse
{
	[CompilerGenerated]
	private readonly EReceiptStatus <ReceiptStatus>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <VerificationResult>k__BackingField; //Field offset: 0x18

	public EReceiptStatus ReceiptStatus
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string VerificationResult
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VerifyResponse(EReceiptStatus receiptStatus, string verificationResult) { }

	[CompilerGenerated]
	public EReceiptStatus get_ReceiptStatus() { }

	[CompilerGenerated]
	public string get_VerificationResult() { }

}

