namespace Game.Start;

public class GameExceptionHandlersBinder
{
	private readonly EndGameModel _endGameModel; //Field offset: 0x10
	private readonly GameErrorHandler _errorHandler; //Field offset: 0x18

	public GameExceptionHandlersBinder(EndGameModel endGameModel, GameErrorHandler errorHandler) { }

	public void Bind() { }

	private void HandleExceptions(string condition, string stacktrace, LogType type) { }

	private void ResourceManagerExceptionHandler(AsyncOperationHandle asyncOperationHandle, Exception exception) { }

	public void Unbind() { }

}

