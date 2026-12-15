namespace Framework.Http.Protocol.Pps;

[Nullable(0)]
[NullableContext(1)]
public class PpsProtocol : IPpsProtocol
{
	private readonly IHttpTransport _transport; //Field offset: 0x10

	public PpsProtocol(IHttpTransport transport) { }

	public override IAwaiter<IEither`2<ProtocolError`1<ReceiptError>, Unit>> AppleAppStoreJws(string url, string uid, AppleAppStoreJwtReceipt receipt) { }

	public override IAwaiter<IEither`2<ProtocolError`1<ReceiptError>, Unit>> GooglePlay(string url, string uid, GooglePlayReceipt receipt) { }

	public override IAwaiter<IEither`2<ProtocolError`1<ReceiptError>, Unit>> Samsung(string url, string uid, SamsungReceipt receipt) { }

	private IAwaiter<IEither`2<ProtocolError`1<ReceiptError>, Unit>> Send(string url, string path, string uid, TReceipt receipt, JsonTypeInfo<TReceipt> receiptTypeInfo) { }

	public override IAwaiter<IEither`2<ProtocolError`1<ReceiptError>, Unit>> Steam(string url, string uid, SteamReceipt receipt) { }

	public override IAwaiter<IEither`2<ProtocolError`1<ReceiptError>, Unit>> Test(string url, string uid, TestReceipt receipt) { }

}

