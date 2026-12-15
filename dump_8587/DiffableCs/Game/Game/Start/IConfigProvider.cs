namespace Game.Start;

public interface IConfigProvider
{

	public IAwaiter<IEither`2<StartGameError, GameConfig>> Provide() { }

}

