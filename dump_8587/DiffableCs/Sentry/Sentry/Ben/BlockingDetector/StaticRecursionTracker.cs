namespace Sentry.Ben.BlockingDetector;

internal class StaticRecursionTracker : IRecursionTracker
{
	[ThreadStatic]
	private static int RecursionCount; //Field offset: 0x80000000

	public StaticRecursionTracker() { }

	public override void Backtrack() { }

	public override bool IsFirstRecursion() { }

	public bool IsRecursive() { }

	public override void Recurse() { }

}

