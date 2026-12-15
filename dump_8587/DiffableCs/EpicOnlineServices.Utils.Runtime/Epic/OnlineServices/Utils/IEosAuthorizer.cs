namespace Epic.OnlineServices.Utils;

public interface IEosAuthorizer
{

	public IAwaiter<IEither`2<String, IdToken>> Login(ConnectInterface connectInterface) { }

}

