namespace Utils.Sentry.TPSO;

public abstract class CrashCase
{
	[CompilerGenerated]
	private readonly object <Locker>k__BackingField; //Field offset: 0x10

	public string FullPath
	{
		 get { } //Length: 997
	}

	public object Locker
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public abstract string Path
	{
		 get { } //Length: 0
	}

	protected CrashCase() { }

	public abstract void Clear() { }

	public string get_FullPath() { }

	[CompilerGenerated]
	public object get_Locker() { }

	public abstract string get_Path() { }

	public abstract Task Handle() { }

}

