namespace UnityEngine.UIElements;

public struct ParameterBinding
{
	[DontCreateProperty]
	[SerializeField]
	private int m_Index; //Field offset: 0x0
	[DontCreateProperty]
	[SerializeField]
	private string m_Name; //Field offset: 0x8

	[CreateProperty]
	public int index
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	[CreateProperty]
	public string name
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public int get_index() { }

	public string get_name() { }

	public void set_index(int value) { }

	public void set_name(string value) { }

}

