namespace Framework.Core.Identified;

[NullableContext(1)]
public interface IIdentified
{

	public string Id
	{
		 get { } //Length: 0
	}

	public string get_Id() { }

}

