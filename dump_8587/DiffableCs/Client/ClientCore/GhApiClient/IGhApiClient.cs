namespace ClientCore.GhApiClient;

public interface IGhApiClient
{

	public IAwaiter<IEither`2<HttpFail, GameResponse>> Game(string authToken) { }

	public IAwaiter<IEither`2<HttpFail, LoginResponse>> LoginSteam(string ticket) { }

	public IAwaiter<IEither`2<HttpFail, LoginResponse>> LoginTest(string uid) { }

}

