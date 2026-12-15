namespace Game.Start;

public interface IEosInitializer
{

	public IAwaiter<StartGameError> Initialize(Options options, EosConfig eosConfig) { }

}

