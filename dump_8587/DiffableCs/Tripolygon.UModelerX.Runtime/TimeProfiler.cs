//Type is in global namespace

public class TimeProfiler : IDisposable
{

	public TimeProfiler(string profileName) { }

	public override void Dispose() { }

	public static void Output(string tag = "") { }

	public static void ResetProfiler() { }

	public static void Start(string name) { }

	public static void Stop(string name) { }

}

