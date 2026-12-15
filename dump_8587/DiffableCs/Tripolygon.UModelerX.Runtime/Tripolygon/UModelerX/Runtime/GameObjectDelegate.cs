namespace Tripolygon.UModelerX.Runtime;

public static class GameObjectDelegate
{
	internal sealed class AddComponentDelegate : MulticastDelegate
	{

		public AddComponentDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(GameObject gameObject, Type type, AsyncCallback callback, object object) { }

		public override Component EndInvoke(IAsyncResult result) { }

		public override Component Invoke(GameObject gameObject, Type type) { }

	}

	internal sealed class CreateObjectDelegate : MulticastDelegate
	{

		public CreateObjectDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(object unityObject, Transform parent, bool worldPositionStay, string undoName, AsyncCallback callback, object object) { }

		public override object EndInvoke(IAsyncResult result) { }

		public override object Invoke(object unityObject, Transform parent, bool worldPositionStay, string undoName) { }

	}

	internal sealed class DestroyObjectDelegate : MulticastDelegate
	{

		public DestroyObjectDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(object unityObject, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(object unityObject) { }

	}

	internal sealed class RecordCompleteObjectDelegate : MulticastDelegate
	{

		public RecordCompleteObjectDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(object unityObject, string undoName, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(object unityObject, string undoName) { }

	}

	internal sealed class RecordObjectDelegate : MulticastDelegate
	{

		public RecordObjectDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(object unityObject, string undoName, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(object unityObject, string undoName) { }

	}

	internal sealed class SetTransformParentDelegate : MulticastDelegate
	{

		public SetTransformParentDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(Transform transform, Transform newParent, bool worldPositionStay, string undoName, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(Transform transform, Transform newParent, bool worldPositionStay, string undoName) { }

	}

	public static CreateObjectDelegate CreateObject; //Field offset: 0x0
	public static AddComponentDelegate AddComponent; //Field offset: 0x8
	public static DestroyObjectDelegate DestroyObject; //Field offset: 0x10
	public static RecordObjectDelegate RecordObject; //Field offset: 0x18
	public static RecordCompleteObjectDelegate RecordCompleteObject; //Field offset: 0x20
	public static SetTransformParentDelegate SetTransformParent; //Field offset: 0x28

}

