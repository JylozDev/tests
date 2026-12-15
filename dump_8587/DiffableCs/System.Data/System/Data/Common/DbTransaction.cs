namespace System.Data.Common;

public abstract class DbTransaction : MarshalByRefObject, IDisposable, IAsyncDisposable
{

	protected DbTransaction() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	public override ValueTask DisposeAsync() { }

	public abstract void Rollback() { }

}

