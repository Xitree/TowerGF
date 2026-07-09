using UnityEngine;

namespace Flower
{ 
	/// <summary>
	/// 用于放置单个塔的区域
	/// </summary>
	[RequireComponent(typeof(Collider))]
	public class SingleTowerPlacementArea : MonoBehaviour, IPlacementArea
	{
		/// <summary>
		/// 要实例化的可视化预制体
		/// </summary>
		public PlacementTile placementTilePrefab;

		/// <summary>
		/// 在该放置点上生成的 <see cref="PlacementTile"/>
		/// </summary>
		PlacementTile m_SpawnedTile;

		/// <summary>
		/// 该区域是否已被占用
		/// </summary>
		bool m_IsOccupied;

		/// <summary>
		/// 初始化可视化瓦片
		/// </summary>
		protected void Awake()
		{
			PlacementTile tileToUse;

			tileToUse = placementTilePrefab;

			if (tileToUse != null)
			{
				m_SpawnedTile = Instantiate(tileToUse);
				m_SpawnedTile.transform.SetParent(transform);
				m_SpawnedTile.transform.localPosition = new Vector3(0f, 0.05f, 0f);
			}
		}

		/// <summary>
		/// 返回 (0, 0)，因为只有一个可用放置点
		/// </summary>
		/// <param name="worldPosition">表示世界空间坐标的 <see cref="Vector3"/>，用于转换。</param>
		/// <param name="sizeOffset">表示物体大小、用于居中的 <see cref="IntVector2"/>。</param>
		public IntVector2 WorldToGrid(Vector3 worldPosition, IntVector2 sizeOffset)
		{
			return new IntVector2(0, 0);
		}

		/// <summary>
		/// 返回 transform.position，因为只有一个可用放置点
		/// </summary>
		/// <param name="gridPosition">网格空间中的坐标</param>
		/// <param name="sizeOffset">表示物体大小、用于居中的 <see cref="IntVector2"/>。</param>
		public Vector3 GridToWorld(IntVector2 gridPosition, IntVector2 sizeOffset)
		{
			return transform.position;
		}

		/// <summary>
		/// 检测该放置区域是否可用
		/// </summary>
		/// <param name="gridPos">网格坐标</param>
		/// <param name="size">物体大小</param>
		public TowerFitStatus Fits(IntVector2 gridPos, IntVector2 size)
		{
			return m_IsOccupied ? TowerFitStatus.Overlaps : TowerFitStatus.Fits;
		}

		/// <summary>
		/// 占用该区域
		/// </summary>
		/// <param name="gridPos"></param>
		/// <param name="size"></param>
		public void Occupy(IntVector2 gridPos, IntVector2 size)
		{
			m_IsOccupied = true;

			if (m_SpawnedTile != null)
			{
				m_SpawnedTile.SetState(PlacementTileState.Filled);
			}
		}

		/// <summary>
		/// 清空该区域
		/// </summary>
		/// <param name="gridPos"></param>
		/// <param name="size"></param>
		public void Clear(IntVector2 gridPos, IntVector2 size)
		{
			m_IsOccupied = false;

			if (m_SpawnedTile != null)
			{
				m_SpawnedTile.SetState(PlacementTileState.Empty);
			}
		}

#if UNITY_EDITOR
		/// <summary>
		/// 在场景视图中将该放置点绘制为一个小球体
		/// </summary>
		void OnDrawGizmos()
		{
			Color prevCol = Gizmos.color;
			Gizmos.color = Color.cyan;

			Matrix4x4 originalMatrix = Gizmos.matrix;
			Gizmos.matrix = transform.localToWorldMatrix;

			Gizmos.DrawWireSphere(Vector3.zero, 1);

			Gizmos.matrix = originalMatrix;
			Gizmos.color = prevCol;

			// 同时绘制图标
			Gizmos.DrawIcon(transform.position + Vector3.up, "build_zone.png", true);
		}
#endif
	}
}