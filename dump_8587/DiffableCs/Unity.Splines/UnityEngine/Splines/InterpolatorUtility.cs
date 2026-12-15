namespace UnityEngine.Splines;

public static class InterpolatorUtility
{
	private static readonly IInterpolator<Single> s_LerpFloat; //Field offset: 0x0
	private static readonly IInterpolator<float2> s_LerpFloat2; //Field offset: 0x8
	private static readonly IInterpolator<float3> s_LerpFloat3; //Field offset: 0x10
	private static readonly IInterpolator<float4> s_LerpFloat4; //Field offset: 0x18
	private static readonly IInterpolator<float2> s_SlerpFloat2; //Field offset: 0x20
	private static readonly IInterpolator<float3> s_SlerpFloat3; //Field offset: 0x28
	private static readonly IInterpolator<quaternion> s_LerpQuaternion; //Field offset: 0x30
	private static readonly IInterpolator<Color> s_LerpColor; //Field offset: 0x38
	private static readonly IInterpolator<Single> s_SmoothStepFloat; //Field offset: 0x40
	private static readonly IInterpolator<float2> s_SmoothStepFloat2; //Field offset: 0x48
	private static readonly IInterpolator<float3> s_SmoothStepFloat3; //Field offset: 0x50
	private static readonly IInterpolator<float4> s_SmoothStepFloat4; //Field offset: 0x58
	private static readonly IInterpolator<quaternion> s_SlerpQuaternion; //Field offset: 0x60

	public static IInterpolator<Color> LerpColor
	{
		 get { } //Length: 79
	}

	public static IInterpolator<Single> LerpFloat
	{
		 get { } //Length: 78
	}

	public static IInterpolator<float2> LerpFloat2
	{
		 get { } //Length: 79
	}

	public static IInterpolator<float3> LerpFloat3
	{
		 get { } //Length: 79
	}

	public static IInterpolator<float4> LerpFloat4
	{
		 get { } //Length: 79
	}

	public static IInterpolator<quaternion> LerpQuaternion
	{
		 get { } //Length: 79
	}

	public static IInterpolator<float2> SlerpFloat2
	{
		 get { } //Length: 79
	}

	public static IInterpolator<float3> SlerpFloat3
	{
		 get { } //Length: 79
	}

	public static IInterpolator<quaternion> SlerpQuaternion
	{
		 get { } //Length: 79
	}

	public static IInterpolator<Single> SmoothStepFloat
	{
		 get { } //Length: 79
	}

	public static IInterpolator<float2> SmoothStepFloat2
	{
		 get { } //Length: 79
	}

	public static IInterpolator<float3> SmoothStepFloat3
	{
		 get { } //Length: 79
	}

	public static IInterpolator<float4> SmoothStepFloat4
	{
		 get { } //Length: 79
	}

	private static InterpolatorUtility() { }

	public static IInterpolator<Color> get_LerpColor() { }

	public static IInterpolator<Single> get_LerpFloat() { }

	public static IInterpolator<float2> get_LerpFloat2() { }

	public static IInterpolator<float3> get_LerpFloat3() { }

	public static IInterpolator<float4> get_LerpFloat4() { }

	public static IInterpolator<quaternion> get_LerpQuaternion() { }

	public static IInterpolator<float2> get_SlerpFloat2() { }

	public static IInterpolator<float3> get_SlerpFloat3() { }

	public static IInterpolator<quaternion> get_SlerpQuaternion() { }

	public static IInterpolator<Single> get_SmoothStepFloat() { }

	public static IInterpolator<float2> get_SmoothStepFloat2() { }

	public static IInterpolator<float3> get_SmoothStepFloat3() { }

	public static IInterpolator<float4> get_SmoothStepFloat4() { }

}

