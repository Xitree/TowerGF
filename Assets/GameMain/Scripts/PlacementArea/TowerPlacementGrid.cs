using System;
using UnityEngine;

namespace Flower
{
	/// <summary>
	/// 由网格构成的塔放置区域。
	/// 其原点位于右下角单元格的中点，可朝任意方向旋转
	/// </summary>
	[RequireComponent(typeof(BoxCollider))]
	public class TowerPlacementGrid : MonoBehaviour, IPlacementArea
	{
		/// <summary>
		/// 用于可视化该网格的预制体
		/// </summary>
		public PlacementTile placementTilePrefab;

		/// <summary>
		/// 网格的尺寸
		/// </summary>
		public IntVector2 dimensions;

		/// <summary>
		/// 单个单元格边长的大小
		/// </summary>
		[Tooltip("该区域中单个网格单元格的边长大小。应与塔的物理网格大小保持一致")]
		public float gridSize = 1;

		/// <summary>
		/// 网格大小的倒数，用于相乘代替相除
		/// </summary>
		float m_InvGridSize;

		/// <summary>
		/// 可用单元格数组
		/// </summary>
		bool[,] m_AvailableCells;

		/// <summary>
		/// <see cref="PlacementTile"/> 数组
		/// </summary>
		PlacementTile[,] m_Tiles;

		/// <summary>
		/// 将世界坐标转换为本地网格坐标
		/// </summary>
		/// <param name="worldLocation">表示世界空间坐标的 <see cref="Vector3"/>，用于转换。</param>
		/// <param name="sizeOffset">表示物体大小、用于居中的 <see cref="IntVector2"/>。</param>
		/// <returns>包含与该位置对应的网格坐标的 <see cref="IntVector2"/>。</returns>
		public IntVector2 WorldToGrid(Vector3 worldLocation, IntVector2 sizeOffset)
		{
			Vector3 localLocation = transform.InverseTransformPoint(worldLocation);

			// 乘以网格大小的倒数
			localLocation *= m_InvGridSize;

			// 按尺寸的一半进行偏移
			var offset = new Vector3(sizeOffset.x * 0.5f, 0.0f, sizeOffset.y * 0.5f);
			localLocation -= offset;

			int xPos = Mathf.RoundToInt(localLocation.x);
			int yPos = Mathf.RoundToInt(localLocation.z);

			return new IntVector2(xPos, yPos);
		}

		/// <summary>
		/// 返回与网格坐标对应的世界坐标
		/// </summary>
		/// <param name="gridPosition">网格空间中的坐标</param>
		/// <param name="sizeOffset">表示物体大小、用于居中的 <see cref="IntVector2"/>。</param>
		/// <returns>包含指定网格单元格对应世界坐标的 Vector3。</returns>
		public Vector3 GridToWorld(IntVector2 gridPosition, IntVector2 sizeOffset)
		{
			// 计算缩放后的本地坐标
			Vector3 localPos = new Vector3(gridPosition.x + (sizeOffset.x * 0.5f), 0, gridPosition.y + (sizeOffset.y * 0.5f)) *
							   gridSize;

			return transform.TransformPoint(localPos);
		}

		/// <summary>
		/// 检测指定单元格范围是否为有效的放置位置
		/// </summary>
		/// <param name="gridPos">网格坐标</param>
		/// <param name="size">物体大小</param>
		/// <returns>指定范围是否可用于放置</returns>
		public TowerFitStatus Fits(IntVector2 gridPos, IntVector2 size)
		{
			// 如果塔的尺寸超出放置区域的尺寸，立即拒绝放置
			if ((size.x > dimensions.x) || (size.y > dimensions.y))
			{
				return TowerFitStatus.OutOfBounds;
			}

			IntVector2 extents = gridPos + size;

			// 超出边界范围
			if ((gridPos.x < 0) || (gridPos.y < 0) ||
				(extents.x > dimensions.x) || (extents.y > dimensions.y))
			{
				return TowerFitStatus.OutOfBounds;
			}

			// 确保塔覆盖的范围内不存在已有的塔
			for (int y = gridPos.y; y < extents.y; y++)
			{
				for (int x = gridPos.x; x < extents.x; x++)
				{
					if (m_AvailableCells[x, y])
					{
						return TowerFitStatus.Overlaps;
					}
				}
			}

			// 走到这里说明位置有效
			return TowerFitStatus.Fits;
		}

		/// <summary>
		/// 将指定的单元格范围标记为已被塔占用
		/// </summary>
		/// <param name="gridPos">网格坐标</param>
		/// <param name="size">物体大小</param>
		public void Occupy(IntVector2 gridPos, IntVector2 size)
		{
			IntVector2 extents = gridPos + size;

			// 校验尺寸和大小
			if ((size.x > dimensions.x) || (size.y > dimensions.y))
			{
				throw new ArgumentOutOfRangeException("size", "Given dimensions do not fit in our grid");
			}

			// 超出边界范围
			if ((gridPos.x < 0) || (gridPos.y < 0) ||
				(extents.x > dimensions.x) || (extents.y > dimensions.y))
			{
				throw new ArgumentOutOfRangeException("gridPos", "Given footprint is out of range of our grid");
			}

			// 填充这些位置
			for (int y = gridPos.y; y < extents.y; y++)
			{
				for (int x = gridPos.x; x < extents.x; x++)
				{
					m_AvailableCells[x, y] = true;

					// 若存在放置瓦片，则更新其状态
					if (m_Tiles != null && m_Tiles[x, y] != null)
					{
						m_Tiles[x, y].SetState(PlacementTileState.Filled);
					}
				}
			}
		}

		/// <summary>
		/// 从网格上移除一座塔，将其对应的单元格标记为未占用
		/// </summary>
		/// <param name="gridPos">网格坐标</param>
		/// <param name="size">物体大小</param>
		public void Clear(IntVector2 gridPos, IntVector2 size)
		{
			IntVector2 extents = gridPos + size;

			// 校验尺寸和大小
			if ((size.x > dimensions.x) || (size.y > dimensions.y))
			{
				throw new ArgumentOutOfRangeException("size", "Given dimensions do not fit in our grid");
			}

			// 超出边界范围
			if ((gridPos.x < 0) || (gridPos.y < 0) ||
				(extents.x > dimensions.x) || (extents.y > dimensions.y))
			{
				throw new ArgumentOutOfRangeException("gridPos", "Given footprint is out of range of our grid");
			}

			// 清空这些位置
			for (int y = gridPos.y; y < extents.y; y++)
			{
				for (int x = gridPos.x; x < extents.x; x++)
				{
					m_AvailableCells[x, y] = false;

					// 若存在放置瓦片，则更新其状态
					if (m_Tiles != null && m_Tiles[x, y] != null)
					{
						m_Tiles[x, y].SetState(PlacementTileState.Empty);
					}
				}
			}
		}

		/// <summary>
		/// 初始化各项数值
		/// </summary>
		protected virtual void Awake()
		{
			ResizeCollider();

			// 初始化空的 bool 数组（默认值为 false，正是我们想要的）
			m_AvailableCells = new bool[dimensions.x, dimensions.y];

			// 预先计算网格大小的倒数，避免每次坐标转换时都做一次除法
			m_InvGridSize = 1 / gridSize;

			SetUpGrid();
		}

		/// <summary>
		/// 设置碰撞体的尺寸和中心点
		/// </summary>
		void ResizeCollider()
		{
			var myCollider = GetComponent<BoxCollider>();
			Vector3 size = new Vector3(dimensions.x, 0, dimensions.y) * gridSize;
			myCollider.size = size;

			// 碰撞体的原点位于左下角
			myCollider.center = size * 0.5f;
		}

		/// <summary>
		/// 实例化用于可视化网格的瓦片对象，并初始化 <see cref="m_AvailableCells" />
		/// </summary>
		protected void SetUpGrid()
		{
			PlacementTile tileToUse;
			tileToUse = placementTilePrefab;

			if (tileToUse != null)
			{
				// 创建一个容器用于存放这些单元格
				var tilesParent = new GameObject("Container");
				tilesParent.transform.parent = transform;
				tilesParent.transform.localPosition = Vector3.zero;
				tilesParent.transform.localRotation = Quaternion.identity;
				m_Tiles = new PlacementTile[dimensions.x, dimensions.y];

				for (int y = 0; y < dimensions.y; y++)
				{
					for (int x = 0; x < dimensions.x; x++)
					{
						Vector3 targetPos = GridToWorld(new IntVector2(x, y), new IntVector2(1, 1));
						targetPos.y += 0.01f;
						PlacementTile newTile = Instantiate(tileToUse);
						newTile.transform.parent = tilesParent.transform;
						newTile.transform.position = targetPos;
						newTile.transform.localRotation = Quaternion.identity;

						m_Tiles[x, y] = newTile;
						newTile.SetState(PlacementTileState.Empty);
					}
				}
			}
		}

#if UNITY_EDITOR
		/// <summary>
		/// 在编辑器/Inspector 校验时，确保碰撞体尺寸正确。
		/// 同时隐藏碰撞体组件，防止用户修改其设置以保证其完整性，
		/// 也借此表明用户无需也不应修改这些值。
		/// </summary>
		void OnValidate()
		{
			// 校验网格大小
			if (gridSize <= 0)
			{
				Debug.LogError("Negative or zero grid size is invalid");
				gridSize = 1;
			}

			// 校验网格尺寸
			if (dimensions.x <= 0 ||
				dimensions.y <= 0)
			{
				Debug.LogError("Negative or zero grid dimensions are invalid");
				dimensions = new IntVector2(Mathf.Max(dimensions.x, 1), Mathf.Max(dimensions.y, 1));
			}

			// 确保碰撞体尺寸正确
			ResizeCollider();

			GetComponent<BoxCollider>().hideFlags = HideFlags.HideInInspector;
		}

		/// <summary>
		/// 在场景视图中绘制网格
		/// </summary>
		void OnDrawGizmos()
		{
			Color prevCol = Gizmos.color;
			Gizmos.color = Color.cyan;

			Matrix4x4 originalMatrix = Gizmos.matrix;
			Gizmos.matrix = transform.localToWorldMatrix;

			// 在本地空间中绘制扁平的立方体
			for (int y = 0; y < dimensions.y; y++)
			{
				for (int x = 0; x < dimensions.x; x++)
				{
					var position = new Vector3((x + 0.5f) * gridSize, 0, (y + 0.5f) * gridSize);
					Gizmos.DrawWireCube(position, new Vector3(gridSize, 0, gridSize));
				}
			}

			Gizmos.matrix = originalMatrix;
			Gizmos.color = prevCol;

			// 同时在中心位置绘制图标
			Vector3 center = transform.TransformPoint(new Vector3(gridSize * dimensions.x * 0.5f,
																  1,
																  gridSize * dimensions.y * 0.5f));
			Gizmos.DrawIcon(center, "build_zone.png", true);
		}
#endif
	}
}