namespace UnityEngine.Rendering.Universal;

internal static class LayerUtility
{
	private static LayerBatch[] s_LayerBatches; //Field offset: 0x0

	public static LayerBatch[] CalculateBatches(Renderer2DData rendererData, out int batchCount) { }

	private static bool CanBatchCameraSortingLayer(int startLayerIndex, SortingLayer[] sortingLayers, Renderer2DData rendererData) { }

	private static bool CanBatchLightsInLayer(int layerIndex1, int layerIndex2, SortingLayer[] sortingLayers, ILight2DCullResult lightCullResult) { }

	private static int FindUpperBoundInBatch(int startLayerIndex, SortingLayer[] sortingLayers, Renderer2DData rendererData) { }

	public static void GetFilterSettings(Renderer2DData rendererData, ref LayerBatch layerBatch, out FilteringSettings filterSettings) { }

	private static void InitializeBatchInfos(SortingLayer[] cachedSortingLayers) { }

	private static void SetupActiveBlendStyles() { }

}

