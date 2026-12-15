namespace UnityEngine;

[NativeType("Runtime/GI/SceneData.h")]
internal struct LightProbeOcclusion
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <m_Occlusion>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <m_OcclusionMaskChannel>e__FixedBuffer
	{
		public sbyte FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <m_ProbeOcclusionLightIndex>e__FixedBuffer
	{
		public int FixedElementField; //Field offset: 0x0

	}

	[FixedBuffer(typeof(int), 4)]
	internal <m_ProbeOcclusionLightIndex>e__FixedBuffer m_ProbeOcclusionLightIndex; //Field offset: 0x0
	[FixedBuffer(typeof(float), 4)]
	internal <m_Occlusion>e__FixedBuffer m_Occlusion; //Field offset: 0x10
	[FixedBuffer(typeof(sbyte), 4)]
	internal <m_OcclusionMaskChannel>e__FixedBuffer m_OcclusionMaskChannel; //Field offset: 0x20

}

