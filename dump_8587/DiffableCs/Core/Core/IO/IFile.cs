namespace Core.IO;

public interface IFile
{

	public IAwaiter<IEither`2<Exception, Unit>> Delete(string path) { }

	public IAwaiter<IEither`2<Exception, Boolean>> Exist(string path) { }

	public IAwaiter<IEither`2<Exception, Byte[]>> Load(string path) { }

	public IAwaiter<IEither`2<Exception, Unit>> Save(string path, Byte[] data) { }

}

