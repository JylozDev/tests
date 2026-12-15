namespace Game.Start;

public class OfflineConfigProvider : IConfigProvider
{
	private readonly Awaiter<IEither`2<StartGameError, GameConfig>> _awaiter; //Field offset: 0x10

	public OfflineConfigProvider() { }

	public override IAwaiter<IEither`2<StartGameError, GameConfig>> Provide() { }

}

