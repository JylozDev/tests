namespace Sentry.Ben.BlockingDetector;

internal interface IRecursionTracker
{

	public void Backtrack() { }

	public bool IsFirstRecursion() { }

	public void Recurse() { }

}

