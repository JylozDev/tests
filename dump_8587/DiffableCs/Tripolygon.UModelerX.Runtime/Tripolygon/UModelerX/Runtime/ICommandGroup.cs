namespace Tripolygon.UModelerX.Runtime;

public interface ICommandGroup
{

	public IEnumerable<ICommand> Commands
	{
		 get { } //Length: 0
	}

	public IEnumerable<ICommand> get_Commands() { }

}

