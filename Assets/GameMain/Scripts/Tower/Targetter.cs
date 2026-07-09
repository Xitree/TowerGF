using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace Flower
{
    public class Targetter : MonoBehaviour
    {
        /// <summary>
        /// 当可锁定目标进入目标碰撞体时触发
        /// </summary>
        public event Action<EntityTargetable> targetEntersRange;

        /// <summary>
        /// 当可锁定目标离开目标碰撞体时触发
        /// </summary>
        public event Action<EntityTargetable> targetExitsRange;

        /// <summary>
        /// 当找到合适的目标时触发
        /// </summary>
        public event Action<EntityTargetable> acquiredTarget;

        /// <summary>
        /// 当当前目标丢失时触发
        /// </summary>
        public event Action lostTarget;

        /// <summary>
        /// 用于指向目标的 Transform
        /// </summary>
        private Transform turret;

        /// <summary>
        /// 炮台 X 轴旋转的范围
        /// </summary>
        private Vector2 turretXRotationRange = new Vector2(0, 359);

        /// <summary>
        /// 炮台是否仅绕 Y 轴旋转
        /// </summary>
        private bool onlyYTurretRotation = true;

        /// <summary>
        /// 搜索频率（次/秒）
        /// </summary>
        public float searchRate;

        /// <summary>
        /// 炮台空闲时的 Y 轴旋转速度（度/秒）
        /// </summary>
        public float idleRotationSpeed = 39f;

        /// <summary>
        /// 空闲时炮台校正 X 轴旋转所需的时间（秒）
        /// </summary>
        public float idleCorrectionTime = 2.0f;

        /// <summary>
        /// 附加在 Targetter 上的碰撞体
        /// </summary>
        private SphereCollider sphereCollider;

        /// <summary>
        /// 炮台在空闲状态下开始旋转前的等待时间（秒）
        /// </summary>
        public float idleWaitTime = 2.0f;

        /// <summary>
        /// 碰撞体内当前的可锁定目标
        /// </summary>
        protected List<EntityTargetable> m_TargetsInRange = new List<EntityTargetable>();

        /// <summary>
        /// 距离允许下次搜索的剩余秒数
        /// </summary>
        protected float m_SearchTimer = 0.0f;

        /// <summary>
        /// 距离炮台开始旋转的剩余秒数
        /// </summary>
        protected float m_WaitTimer = 0.0f;

        /// <summary>
        /// 当前锁定的目标
        /// </summary>
        protected EntityTargetable m_CurrrentTargetable;

        /// <summary>
        /// 用于 X 轴旋转校正的计时器
        /// </summary>
        protected float m_XRotationCorrectionTime;

        /// <summary>
        /// 上一帧是否存在可锁定目标
        /// </summary>
        protected bool m_HadTarget;

        /// <summary>
        /// 炮台当前的旋转速度
        /// </summary>
        protected float m_CurrentRotationSpeed;


        private EnumAlignment alignment;

        /// <summary>
        /// 返回当前目标
        /// </summary>
        public EntityTargetable GetTarget()
        {
            return m_CurrrentTargetable;
        }

        /// <summary>
        /// 清空当前目标列表并清除所有事件
        /// </summary>
        public void ResetTargetter()
        {
            m_SearchTimer = searchRate;
            m_WaitTimer = idleWaitTime;

            m_TargetsInRange.Clear();
            m_CurrrentTargetable = null;

            targetEntersRange = null;
            targetExitsRange = null;
            acquiredTarget = null;
            lostTarget = null;

            // 重置炮台朝向
            if (turret != null)
            {
                turret.localRotation = Quaternion.identity;
            }
        }

        /// <summary>
        /// 返回碰撞体内的所有目标。此列表不可修改，它是 Targetter 的工作列表，
        /// 修改它可能会破坏 Targetter 的正常运行
        /// </summary>
        public List<EntityTargetable> GetAllTargets()
        {
            return m_TargetsInRange;
        }

        /// <summary>
        /// 检查目标是否有效
        /// </summary>
        /// <param name="targetable">待检查的目标</param>
        /// <returns>目标有效返回 true，否则返回 false</returns>
        protected virtual bool IsTargetableValid(EntityTargetable targetable)
        {
            if (targetable == null || alignment == EnumAlignment.None || targetable.Alignment == EnumAlignment.None)
            {
                return false;
            }

            return targetable.Available && !targetable.IsDead && alignment != targetable.Alignment;
        }

        /// <summary>
        /// 离开触发器时，将有效的可锁定目标从跟踪列表中移除
        /// </summary>
        /// <param name="other">碰撞中的另一个碰撞体</param>
        protected virtual void OnTriggerExit(Collider other)
        {
            var targetable = other.GetComponent<EntityTargetable>();
            if (!IsTargetableValid(targetable))
            {
                return;
            }

            m_TargetsInRange.Remove(targetable);
            if (targetExitsRange != null)
            {
                targetExitsRange(targetable);
            }
            if (targetable == m_CurrrentTargetable)
            {
                OnTargetRemoved(targetable);
            }
            else
            {
                // 若不是当前目标，只需取消订阅；若是当前目标，OnTargetRemoved 会处理上述逻辑
                //targetable.removed -= OnTargetRemoved;
                targetable.OnHidden -= OnTargetRemoved;
                targetable.OnDead -= OnTargetRemoved;
            }
        }

        /// <summary>
        /// 进入触发器时，将有效的可锁定目标添加到跟踪列表
        /// </summary>
        /// <param name="other">碰撞中的另一个碰撞体</param>
        protected virtual void OnTriggerEnter(Collider other)
        {
            var targetable = other.GetComponent<EntityTargetable>();
            if (!IsTargetableValid(targetable))
            {
                return;
            }
            //targetable.removed += OnTargetRemoved;
            targetable.OnHidden += OnTargetRemoved;
            targetable.OnDead += OnTargetRemoved;
            m_TargetsInRange.Add(targetable);
            if (targetEntersRange != null)
            {
                targetEntersRange(targetable);
            }
        }

        /// <summary>
        /// 在当前跟踪的目标中返回最近的一个
        /// </summary>
        /// <returns>存在时返回最近的目标，否则返回 null</returns>
        protected virtual EntityTargetable GetNearestTargetable()
        {
            int length = m_TargetsInRange.Count;

            if (length == 0)
            {
                return null;
            }

            EntityTargetable nearest = null;
            float distance = float.MaxValue;
            for (int i = length - 1; i >= 0; i--)
            {
                EntityTargetable targetable = m_TargetsInRange[i];
                if (targetable == null || !targetable.Available || targetable.IsDead)
                {
                    m_TargetsInRange.RemoveAt(i);
                    continue;
                }
                float currentDistance = Vector3.Distance(transform.position, targetable.transform.position);
                if (currentDistance < distance)
                {
                    distance = currentDistance;
                    nearest = targetable;
                }
            }

            return nearest;
        }

        public void OnInit(object userData)
        {
            sphereCollider = GetComponent<SphereCollider>();
        }

        /// <summary>
        /// 启动搜索计时器
        /// </summary>
        public void OnShow(object userData)
        {
            m_SearchTimer = searchRate;
            m_WaitTimer = idleWaitTime;

            enabled = true;
        }


        public void OnUpdate(float elapseSeconds, float realElapseSeconds)
        {
            m_SearchTimer -= elapseSeconds;

            if (m_SearchTimer <= 0.0f && m_CurrrentTargetable == null && m_TargetsInRange.Count > 0)
            {
                m_CurrrentTargetable = GetNearestTargetable();
                if (m_CurrrentTargetable != null)
                {
                    if (acquiredTarget != null)
                    {
                        acquiredTarget(m_CurrrentTargetable);
                    }
                    m_SearchTimer = searchRate;
                }
            }

            AimTurret();

            m_HadTarget = m_CurrrentTargetable != null;
        }

        public void OnHide(bool isShutdown, object userData)
        {
            EmptyTurret();
            SetSearchRangeZero();
            enabled = false;
            alignment = EnumAlignment.None;
        }

        /// <summary>
        /// 由单位死亡/隐藏事件或当前目标离开范围时触发，并触发 lostTarget 事件
        /// </summary>
        void OnTargetRemoved(EntityTargetable target)
        {
            //target.removed -= OnTargetRemoved;
            target.OnHidden -= OnTargetRemoved;
            target.OnDead -= OnTargetRemoved;
            if (m_CurrrentTargetable != null && target.Id == m_CurrrentTargetable.Id)
            {
                if (lostTarget != null)
                {
                    lostTarget();
                }
                m_HadTarget = false;
                m_TargetsInRange.Remove(m_CurrrentTargetable);
                m_CurrrentTargetable = null;
                m_XRotationCorrectionTime = 0.0f;
            }
            else // 不是当前目标，从目标列表中查找并移除
            {
                for (int i = 0; i < m_TargetsInRange.Count; i++)
                {
                    if (m_TargetsInRange[i].Id == target.Id)
                    {
                        m_TargetsInRange.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// 将炮台瞄准当前目标
        /// </summary>
        protected virtual void AimTurret()
        {
            if (turret == null)
            {
                return;
            }

            if (m_CurrrentTargetable == null) // 执行空闲旋转
            {
                if (m_WaitTimer > 0)
                {
                    m_WaitTimer -= Time.deltaTime;
                    if (m_WaitTimer <= 0)
                    {
                        m_CurrentRotationSpeed = (UnityEngine.Random.value * 2 - 1) * idleRotationSpeed;
                    }
                }
                else
                {
                    Vector3 euler = turret.rotation.eulerAngles;
                    euler.x = Mathf.Lerp(Wrap180(euler.x), 0, m_XRotationCorrectionTime);
                    m_XRotationCorrectionTime = Mathf.Clamp01((m_XRotationCorrectionTime + Time.deltaTime) / idleCorrectionTime);
                    euler.y += m_CurrentRotationSpeed * Time.deltaTime;

                    turret.eulerAngles = euler;
                }
            }
            else
            {
                m_WaitTimer = idleWaitTime;

                Vector3 targetPosition = m_CurrrentTargetable.transform.position;
                if (onlyYTurretRotation)
                {
                    targetPosition.y = turret.position.y;
                }
                Vector3 direction = targetPosition - turret.position;
                Quaternion look = Quaternion.LookRotation(direction, Vector3.up);
                Vector3 lookEuler = look.eulerAngles;
                // 将旋转转换为 -180/180 范围，以便用最小/最大值进行钳制
                float x = Wrap180(lookEuler.x);
                lookEuler.x = Mathf.Clamp(x, turretXRotationRange.x, turretXRotationRange.y);
                look.eulerAngles = lookEuler;
                turret.rotation = look;
            }
        }

        /// <summary>
        /// 将角度转换为 -180/180 范围的简单函数
        /// </summary>
        static float Wrap180(float angle)
        {
            angle %= 360;
            if (angle < -180)
            {
                angle += 360;
            }
            else if (angle > 180)
            {
                angle -= 360;
            }
            return angle;
        }

        public void SetTurret(Transform tf)
        {
            this.turret = tf;
        }

        public void EmptyTurret()
        {
            this.turret = null;
        }

        public void SetAlignment(EnumAlignment enumAlignment)
        {
            this.alignment = enumAlignment;
        }

        public void SetSearchRange(float range)
        {
            sphereCollider.radius = range;
        }

        public void SetSearchRangeZero()
        {
            sphereCollider.radius = 0;
        }

    }
}
