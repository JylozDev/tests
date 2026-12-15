namespace DevToDev.Core.Internal.Networks;

internal interface IRequest
{

	public Task<Response> Send() { }

}

