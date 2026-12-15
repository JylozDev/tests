namespace Tripolygon.UModelerX.Runtime;

public class UnityObjectLinkDelegate
{
	internal sealed class GetLinkDataFromObjectDelegate : MulticastDelegate
	{

		public GetLinkDataFromObjectDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(object targetObject, out string unityGUID, out long unityLocalFileID, out string unityPath, AsyncCallback callback, object object) { }

		public override bool EndInvoke(out string unityGUID, out long unityLocalFileID, out string unityPath, IAsyncResult result) { }

		public override bool Invoke(object targetObject, out string unityGUID, out long unityLocalFileID, out string unityPath) { }

	}

	internal sealed class GetObjectFromLinkDataDelegate : MulticastDelegate
	{

		public GetObjectFromLinkDataDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string unityGUID, long unityLocalFileID, string unityPath, AsyncCallback callback, object object) { }

		public override object EndInvoke(IAsyncResult result) { }

		public override object Invoke(string unityGUID, long unityLocalFileID, string unityPath) { }

	}

	public static GetObjectFromLinkDataDelegate GetObjectFromLinkData; //Field offset: 0x0
	public static GetLinkDataFromObjectDelegate GetLinkDataFromObject; //Field offset: 0x8

	public UnityObjectLinkDelegate() { }

}

