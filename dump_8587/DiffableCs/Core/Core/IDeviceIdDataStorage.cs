namespace Core;

public interface IDeviceIdDataStorage
{

	public IAwaiter<IEither`2<Exception, Boolean>> Exist() { }

	public IAwaiter<IEither`2<Exception, String>> Load() { }

	public IAwaiter<IEither`2<Exception, Unit>> Save(string deviceId) { }

}

