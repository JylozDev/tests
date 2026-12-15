namespace DevToDev.Utils;

internal interface IValidator
{

	public bool ValidateNull(string methodName, string valueName, T value) { }

	public bool ValidateNullOrEmpty(string methodName, string valueName, string value) { }

}

