namespace Epic.OnlineServices;

internal interface IGettable
{

	public void Get(out T other, TEnum enumValue, Nullable<Int32> arrayLength) { }

}

