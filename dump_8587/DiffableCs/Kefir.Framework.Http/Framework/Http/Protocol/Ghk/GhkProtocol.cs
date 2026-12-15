namespace Framework.Http.Protocol.Ghk;

[Nullable(0)]
[NullableContext(1)]
public class GhkProtocol : IGhkProtocol
{
	private const int _errorStatusCode = 422; //Field offset: 0x0
	private readonly IHttpTransport _transport; //Field offset: 0x10

	public GhkProtocol(IHttpTransport transport) { }

	public override IAwaiter<IEither`2<ProtocolError`1<ForwardTokenError>, ForwardTokenResponse>> ForwardToken(string url, string authToken) { }

	public override IAwaiter<IEither`2<ProtocolError`1<GameError>, GameResponse>> Game(string url, string authToken) { }

	public override IAwaiter<IEither`2<ProtocolError`1<GetLinkError>, LinkResponse>> GetLink(string url, string authToken) { }

	public override IAwaiter<IEither`2<ProtocolError`1<GuestError>, GuestResponse>> Guest(string url, string deviceId) { }

	public override IAwaiter<IEither`2<ProtocolError`1<LegacyError>, LegacyResponse>> Legacy(string url, string deviceId, string uid, string token) { }

	public override IAwaiter<IEither`2<ProtocolError`1<LinkError>, Unit>> Link(string url, string authToken, Credentials credentials) { }

	public override IAwaiter<IEither`2<ProtocolError`1<LoginError>, LoginResponse>> Login(string url, Credentials credentials) { }

	public override IAwaiter<IEither`2<ProtocolError`1<OpsTokenError>, OpsTokenResponse>> OpsToken(string url, string authToken) { }

}

