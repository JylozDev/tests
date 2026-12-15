namespace Framework.Http.Protocol.Pps;

[NullableContext(1)]
public interface IPpsProtocol
{

	public IAwaiter<IEither`2<ProtocolError`1<ReceiptError>, Unit>> AppleAppStoreJws(string url, string uid, AppleAppStoreJwtReceipt receipt) { }

	public IAwaiter<IEither`2<ProtocolError`1<ReceiptError>, Unit>> GooglePlay(string url, string uid, GooglePlayReceipt receipt) { }

	public IAwaiter<IEither`2<ProtocolError`1<ReceiptError>, Unit>> Samsung(string url, string uid, SamsungReceipt receipt) { }

	public IAwaiter<IEither`2<ProtocolError`1<ReceiptError>, Unit>> Steam(string url, string uid, SteamReceipt receipt) { }

	public IAwaiter<IEither`2<ProtocolError`1<ReceiptError>, Unit>> Test(string url, string uid, TestReceipt receipt) { }

}

