using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Flower
{
    /// <summary>
    /// 表示一个可放置塔的放置区域接口
    /// </summary>
    public interface IPlacementArea
    {
        /// <summary>
        /// 获取该对象的 transform
        /// </summary>
        Transform transform { get; }

        /// <summary>
        /// 根据给定的世界坐标计算对应的网格坐标，并按指定尺寸进行居中偏移
        /// </summary>
        IntVector2 WorldToGrid(Vector3 worldPosition, IntVector2 sizeOffset);

        /// <summary>
        /// 根据给定的网格坐标计算吸附后的世界坐标
        /// </summary>
        Vector3 GridToWorld(IntVector2 gridPosition, IntVector2 sizeOffset);

        /// <summary>
        /// 获取指定尺寸的物体在给定位置上是否可以放入该网格
        /// </summary>
        /// <param name="gridPos">网格坐标</param>
        /// <param name="size">物体大小</param>
        /// <returns>若该物体可放在 <paramref name="gridPos"/> 处则返回成功状态</returns>
        TowerFitStatus Fits(IntVector2 gridPos, IntVector2 size);

        /// <summary>
        /// 占用该放置区域上指定的空间
        /// </summary>
        /// <param name="gridPos">网格坐标</param>
        /// <param name="size">物体大小</param>
        void Occupy(IntVector2 gridPos, IntVector2 size);

        /// <summary>
        /// 清除该放置区域上指定的空间
        /// </summary>
        /// <param name="gridPos">网格坐标</param>
        /// <param name="size">物体大小</param>
        void Clear(IntVector2 gridPos, IntVector2 size);
    }

    public static class PlacementAreaExtensions
    {
        /// <summary>
        /// 将给定的世界坐标吸附到该网格上
        /// </summary>
        public static Vector3 Snap(this IPlacementArea placementArea, Vector3 worldPosition, IntVector2 sizeOffset)
        {
            // 计算最近的网格坐标，再将其转换回世界空间
            return placementArea.GridToWorld(placementArea.WorldToGrid(worldPosition, sizeOffset), sizeOffset);
        }
    }
}


