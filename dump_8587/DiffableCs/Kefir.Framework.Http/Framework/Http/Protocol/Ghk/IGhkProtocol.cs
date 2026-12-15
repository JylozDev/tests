namespace Framework.Http.Protocol.Ghk;

[NullableContext(1)]
public interface IGhkProtocol
{

	public IAwaiter<IEither`2<ProtocolError`1<ForwardTokenError>, ForwardTokenResponse>> ForwardToken(string url, string authToken) { }

	public IAwaiter<IEither`2<ProtocolError`1<GameError>, GameResponse>> Game(string url, string authToken) { }

	public IAwaiter<IEither`2<ProtocolError`1<GetLinkError>, LinkResponse>> GetLink(string url, string authToken) { }

	public IAwaiter<IEither`2<ProtocolError`1<GuestError>, GuestResponse>> Guest(string url, string deviceId) { }

	public IAwaiter<IEither`2<ProtocolError`1<LegacyError>, LegacyResponse>> Legacy(string url, string deviceId, string uid, string token) { }

	public IAwaiter<IEither`2<ProtocolError`1<LinkError>, Unit>> Link(string url, string authToken, Credentials credentials) { }

	public IAwaiter<IEither`2<ProtocolError`1<LoginError>, LoginResponse>> Login(string url, Credentials credentials) { }

	public IAwaiter<IEither`2<ProtocolError`1<OpsTokenError>, OpsTokenResponse>> OpsToken(string url, string authToken) { }

}

