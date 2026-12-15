namespace DevToDev.Core.External.Modules.AntiCheat;

internal interface IAntiCheatModule
{

	public Task<VerifyResponse> VerifyReceipt(string receipt) { }

}

