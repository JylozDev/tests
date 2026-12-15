namespace System.Data;

public sealed class StateChangeEventArgs : EventArgs
{
	private ConnectionState _originalState; //Field offset: 0x10
	private ConnectionState _currentState; //Field offset: 0x14

	public StateChangeEventArgs(ConnectionState originalState, ConnectionState currentState) { }

}

