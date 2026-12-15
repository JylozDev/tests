namespace DevToDev.Core.Internal.Restrictions;

internal interface IBounder
{

	public string DeleteNonPrintCharacters(string value) { }

	public string MaxStringLength(string method, string argument, string value, int max) { }

}

