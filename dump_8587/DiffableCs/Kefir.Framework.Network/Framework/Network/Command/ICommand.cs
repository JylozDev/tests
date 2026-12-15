namespace Framework.Network.Command;

public interface ICommand : IDisposable
{

	public void Execute(long ts) { }

}

