namespace Game.Start.ReferencesProvider;

public interface IReferencesProvider
{

	public IAwaiter<IEither`2<StartGameError, References>> Provide(List<String> referencesUrls, string referencesHash) { }

}

