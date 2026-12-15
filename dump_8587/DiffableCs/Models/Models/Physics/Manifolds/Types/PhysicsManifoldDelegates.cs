namespace Models.Physics.Manifolds.Types;

public static class PhysicsManifoldDelegates
{
	internal sealed class ManifoldBatchTestDelegate : MulticastDelegate
	{

		public ManifoldBatchTestDelegate`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(in Span<T>& inputs, in ManifoldSettings settings, in Span<NarrowPhaseContactCache>& contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in Span<ManifoldTestOutputPointer>& outputPointers, in ManifoldPoint[] outputMemory, AsyncCallback callback, object object) { }

		public override void EndInvoke(in Span<T>& inputs, in ManifoldSettings settings, in Span<NarrowPhaseContactCache>& contactCachesPrev, in Span<ManifoldTestOutputPointer>& outputPointers, in ManifoldPoint[] outputMemory, IAsyncResult result) { }

		public override void Invoke(in Span<T>& inputs, in ManifoldSettings settings, in Span<NarrowPhaseContactCache>& contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in Span<ManifoldTestOutputPointer>& outputPointers, in ManifoldPoint[] outputMemory) { }

	}

	internal sealed class ManifoldTestDelegate : MulticastDelegate
	{

		public ManifoldTestDelegate`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(in T input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory, AsyncCallback callback, object object) { }

		public override int EndInvoke(in T input, in ManifoldSettings settings, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory, IAsyncResult result) { }

		public override int Invoke(in T input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

	}


}

