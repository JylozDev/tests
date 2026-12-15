namespace UnityEngine.Android;

[NativeHeader("Modules/AndroidJNI/Public/AndroidInsets.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("AndroidInsets", StaticAccessorType::DoubleColon (2))]
internal class AndroidInsets
{
	private IntPtr m_NativeHandle; //Field offset: 0x10

	[RequiredByNativeCode(GenerateProxy = True)]
	private void SetNativeHandle(IntPtr ptr) { }

}

