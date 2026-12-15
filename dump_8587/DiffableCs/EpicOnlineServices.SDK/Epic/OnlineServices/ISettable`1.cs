namespace Epic.OnlineServices;

internal interface ISettable : IDisposable
{

	public void Set(ref T other) { }

}

