using UnityEngine;

namespace Flower
{
	/// <summary>
	/// 放置瓦片可能处于的状态
	/// </summary>
	public enum PlacementTileState
	{
		Filled,
		Empty
	}

	/// <summary>
	/// 用于展示塔可放置位置的简单类
	/// </summary>
	public class PlacementTile : MonoBehaviour
	{
		/// <summary>
		/// 该瓦片为空时使用的材质
		/// </summary>
		public Material emptyMaterial;
		/// <summary>
		/// 该瓦片已被占用时使用的材质
		/// </summary>
		public Material filledMaterial;
		/// <summary>
		/// 需要更换材质的渲染器
		/// </summary>
		public Renderer tileRenderer;

		/// <summary>
		/// 更新该放置瓦片的状态
		/// </summary>
		public void SetState(PlacementTileState newState)
		{
			switch (newState)
			{
				case PlacementTileState.Filled:
					if (tileRenderer != null && filledMaterial != null)
					{
						tileRenderer.sharedMaterial = filledMaterial;
					}
					break;
				case PlacementTileState.Empty:
					if (tileRenderer != null && emptyMaterial != null)
					{
						tileRenderer.sharedMaterial = emptyMaterial;
					}
					break;
			}
		}
	}
}