namespace Core.IO;

public interface IDirectory
{

	public IAwaiter<IEither`2<Exception, Unit>> CreateDirectory(string path) { }

	public IAwaiter<IEither`2<Exception, String[]>> GetFiles(string path) { }

}

