namespace Sentry.Internal;

[DebuggerStepThrough]
internal class SampleRandHelperAdapter : ISampleRandHelper
{

	public SampleRandHelperAdapter() { }

	[DebuggerStepThrough]
	[NullableContext(1)]
	public override double GenerateSampleRand(string traceId) { }

}

