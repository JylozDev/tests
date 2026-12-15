namespace UnityEngine;

[NativeType("Runtime/Camera/LightProbeStructs.h")]
internal struct Tetrahedron
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <indices>e__FixedBuffer
	{
		public int FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <neighbors>e__FixedBuffer
	{
		public int FixedElementField; //Field offset: 0x0

	}

	[FixedBuffer(typeof(int), 4)]
	internal <indices>e__FixedBuffer indices; //Field offset: 0x0
	[FixedBuffer(typeof(int), 4)]
	internal <neighbors>e__FixedBuffer neighbors; //Field offset: 0x10
	internal Matrix3x4f matrix; //Field offset: 0x20
	internal bool isValid; //Field offset: 0x50

}

