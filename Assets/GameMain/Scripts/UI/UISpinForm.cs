using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using Flower.Data;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;
using GameFramework.Localization;

namespace Flower
{
    public class UISpinForm : UGuiFormEx
    {
        public Button spinButton;
        public Button closeButton;
        public Transform spinTransform;

        protected override void OnInit(object userData)
        {
            base.OnInit(userData);
            spinButton.onClick.AddListener(OnSpinButtonClick);
            closeButton.onClick.AddListener(OnCloseButtonClick);
        }

        protected override void OnOpen(object userData)
        {
            base.OnOpen(userData);
            spinTransform.localRotation = Quaternion.identity;
        }

        protected override void OnClose(bool isShutdown, object userData)
        {
            base.OnClose(isShutdown, userData);
        }

        private void OnSpinButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_forward);
            SpinController.GetInstance().Spin(1, (SpinAck ack) =>
            {
                SpinToIndex(ack.index, ack.rewardItems,3, 2f);
            });
        }
        
        /// <summary>
        /// 让转盘转动 n 圈并停在第 index 个格子（0~7）
        /// </summary>
        public void SpinToIndex(int index, List<RewardData> rewards,int rounds = 3, float duration = 2f)
        {
            int segmentCount = 8;
            float anglePerSegment = 360f / segmentCount;

            // 计算目标角度（注意要倒着转，所以用负数）
            float targetAngle = -(rounds * 360f + index * anglePerSegment);

            // 重置初始角度（可选）
            spinTransform.localRotation = Quaternion.identity;

            // 使用 DOTween 执行旋转
            spinTransform.DOLocalRotate(
                new Vector3(0, 0, targetAngle),
                duration,
                RotateMode.FastBeyond360
            ).SetEase(Ease.OutCubic).OnComplete(()=>
            {
                GameEntry.Sound.PlaySound(EnumSound.ui_sound_forward);
                GameEntry.UI.OpenUIForm(EnumUIForm.UIRewardForm,rewards);
            }); // 可用 Ease.OutBack、OutCubic 等缓动实现减速效果
        }

        private void OnCloseButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_back);
            Close();
        }
    }
}


