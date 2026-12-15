namespace Models.Models.Request;

public class RequestModel
{
	private bool _requested; //Field offset: 0x0
	private T _arg; //Field offset: 0x0

	public T Arg
	{
		 get { } //Length: 11
	}

	public bool IsRequested
	{
		 get { } //Length: 5
	}

	public RequestModel`1() { }

	public void Clear() { }

	public T get_Arg() { }

	public bool get_IsRequested() { }

	public void SetRequest(T arg) { }

}

