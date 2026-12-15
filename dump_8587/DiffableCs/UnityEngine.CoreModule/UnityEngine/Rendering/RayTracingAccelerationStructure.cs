namespace UnityEngine.Rendering;

[MovedFrom("UnityEngine.Experimental.Rendering")]
public sealed class RayTracingAccelerationStructure : IDisposable
{
	public static class BindingsMarshaller
	{

		public static IntPtr ConvertToNative(RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	}

	internal struct BuildSettings
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private RayTracingAccelerationStructureBuildFlags <buildFlags>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private Vector3 <relativeOrigin>k__BackingField; //Field offset: 0x4

		public RayTracingAccelerationStructureBuildFlags buildFlags
		{
			[CompilerGenerated]
			 set { } //Length: 3
		}

		public Vector3 relativeOrigin
		{
			[CompilerGenerated]
			 set { } //Length: 16
		}

		public BuildSettings() { }

		[CompilerGenerated]
		public void set_buildFlags(RayTracingAccelerationStructureBuildFlags value) { }

		[CompilerGenerated]
		public void set_relativeOrigin(Vector3 value) { }

	}

	internal enum ManagementMode : int
	{
		Manual = 0,
		Automatic = 1,
	}

	[Flags]
	internal enum RayTracingModeMask : int
	{
		Nothing = 0,
		Static = 2,
		DynamicTransform = 4,
		DynamicGeometry = 8,
		DynamicGeometryManualUpdate = 16,
		Everything = 30,
	}

	internal struct Settings
	{
		public ManagementMode managementMode; //Field offset: 0x0
		public RayTracingModeMask rayTracingModeMask; //Field offset: 0x4
		public int layerMask; //Field offset: 0x8
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private RayTracingAccelerationStructureBuildFlags <buildFlagsStaticGeometries>k__BackingField; //Field offset: 0xC
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private RayTracingAccelerationStructureBuildFlags <buildFlagsDynamicGeometries>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private bool <enableCompaction>k__BackingField; //Field offset: 0x14

		public RayTracingAccelerationStructureBuildFlags buildFlagsDynamicGeometries
		{
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public RayTracingAccelerationStructureBuildFlags buildFlagsStaticGeometries
		{
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public bool enableCompaction
		{
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Settings() { }

		[CompilerGenerated]
		public void set_buildFlagsDynamicGeometries(RayTracingAccelerationStructureBuildFlags value) { }

		[CompilerGenerated]
		public void set_buildFlagsStaticGeometries(RayTracingAccelerationStructureBuildFlags value) { }

		[CompilerGenerated]
		public void set_enableCompaction(bool value) { }

	}

	internal IntPtr m_Ptr; //Field offset: 0x10

	public RayTracingAccelerationStructure(Settings settings) { }

	public int AddInstance(in RayTracingMeshInstanceConfig config, Matrix4x4 matrix, Nullable<Matrix4x4> prevMatrix = null, uint id = 4294967295) { }

	[FreeFunction("RayTracingAccelerationStructure_Bindings::AddMeshInstance", HasExplicitThis = True)]
	private int AddMeshInstance(RayTracingMeshInstanceConfig config, Matrix4x4 matrix, Matrix4x4* prevMatrix, uint id = 4294967295) { }

	private static int AddMeshInstance_Injected(IntPtr _unity_self, in RayTracingMeshInstanceConfig config, in Matrix4x4 matrix, Matrix4x4* prevMatrix, uint id) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::ClearInstances", HasExplicitThis = True)]
	public void ClearInstances() { }

	private static void ClearInstances_Injected(IntPtr _unity_self) { }

	[FreeFunction("RayTracingAccelerationStructure_Bindings::Create")]
	private static IntPtr Create(Settings desc) { }

	private static IntPtr Create_Injected(in Settings desc) { }

	[FreeFunction("RayTracingAccelerationStructure_Bindings::Destroy")]
	private static void Destroy(RayTracingAccelerationStructure accelStruct) { }

	private static void Destroy_Injected(IntPtr accelStruct) { }

	public override void Dispose() { }

	private void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public void RemoveInstance(int handle) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::RemoveInstance", HasExplicitThis = True)]
	private void RemoveInstance_InstanceID(int instanceID) { }

	private static void RemoveInstance_InstanceID_Injected(IntPtr _unity_self, int instanceID) { }

	public void UpdateInstanceID(int handle, uint instanceID) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::UpdateInstanceID", HasExplicitThis = True)]
	private void UpdateInstanceID_Handle(int handle, uint id) { }

	private static void UpdateInstanceID_Handle_Injected(IntPtr _unity_self, int handle, uint id) { }

	public void UpdateInstanceMask(int handle, uint mask) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::UpdateInstanceMask", HasExplicitThis = True)]
	private void UpdateInstanceMask_Handle(int handle, uint mask) { }

	private static void UpdateInstanceMask_Handle_Injected(IntPtr _unity_self, int handle, uint mask) { }

	public void UpdateInstanceTransform(int handle, Matrix4x4 matrix) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::UpdateInstanceTransform", HasExplicitThis = True)]
	private void UpdateInstanceTransform_Handle(int handle, Matrix4x4 matrix) { }

	private static void UpdateInstanceTransform_Handle_Injected(IntPtr _unity_self, int handle, in Matrix4x4 matrix) { }

}

