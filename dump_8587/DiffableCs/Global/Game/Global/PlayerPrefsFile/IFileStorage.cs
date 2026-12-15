namespace Game.Global.PlayerPrefsFile;

public interface IFileStorage
{

	public Maybe<Exception> Delete() { }

	public bool Exist() { }

	public Task<IEither`2<Exception, Byte[]>> Read() { }

	public Task<Maybe`1<Exception>> Write(Byte[] value) { }

}

