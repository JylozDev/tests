namespace Core;

public class IdentifiedProperty : IIdentified
{
	[SerializeField]
	private string _id; //Field offset: 0x0

	public override string Id
	{
		 get { } //Length: 5
	}

	public IdentifiedProperty`1(string id) { }

	public IdentifiedProperty`1() { }

	public override string get_Id() { }

}

