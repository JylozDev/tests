namespace Game.Start.GameTokenProvider;

public interface ITokenProvider
{

	public IAwaiter<IEither`2<StartGameError, String>> Provide() { }

}

