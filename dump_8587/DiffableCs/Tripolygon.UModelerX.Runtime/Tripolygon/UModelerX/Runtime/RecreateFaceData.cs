namespace Tripolygon.UModelerX.Runtime;

public class RecreateFaceData
{
	internal sealed class LoopCheckerDelegate : MulticastDelegate
	{

		public LoopCheckerDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ref EdLoopHelper loop, ref List<Int32>& loopIDs, AsyncCallback callback, object object) { }

		public override void EndInvoke(ref EdLoopHelper loop, ref List<Int32>& loopIDs, IAsyncResult result) { }

		public override void Invoke(ref EdLoopHelper loop, ref List<Int32>& loopIDs) { }

	}

	public int FaceID; //Field offset: 0x10
	public List<Int32> FaceLoopIDs; //Field offset: 0x18
	public List<List`1<Int32>> FaceHoleLoopIDs; //Field offset: 0x20
	public LoopCheckerDelegate LoopChecker; //Field offset: 0x28

	public RecreateFaceData() { }

	public void CollectFaceData(EdMesh edMesh, int faceID) { }

}

