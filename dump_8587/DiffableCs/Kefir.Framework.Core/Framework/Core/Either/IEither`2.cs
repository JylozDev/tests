namespace Framework.Core.Either;

[NullableContext(1)]
public interface IEither
{

	public TLeft AsLeft
	{
		 get { } //Length: 0
	}

	public TRight AsRight
	{
		 get { } //Length: 0
	}

	public bool IsLeft
	{
		 get { } //Length: 0
	}

	public bool IsRight
	{
		 get { } //Length: 0
	}

	public TLeft get_AsLeft() { }

	public TRight get_AsRight() { }

	public bool get_IsLeft() { }

	public bool get_IsRight() { }

}

