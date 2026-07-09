using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using Flower.Data;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;
using GameFramework.Localization;
using GameFramework.Resource;
using TMPro;

namespace Flower
{
    public class UIRewardForm : UGuiFormEx
    {
        public Button claimButton;
        public Button closeButton;
        public Transform rewardRoot;
        public Transform[] rewardItems;
        private List<RewardData> rewardDatas;
        
        protected override void OnInit(object userData)
        {
            base.OnInit(userData);
            claimButton.onClick.AddListener(OnCloseButtonClick);
            closeButton.onClick.AddListener(OnCloseButtonClick);
        }

        protected override void OnOpen(object userData)
        {
            base.OnOpen(userData);
            for (int i = 0; i < rewardItems.Length; i++)
            {
                rewardItems[i].gameObject.SetActive(false);
            }
            rewardDatas = userData as List<RewardData>;
            // 先停止所有Tween，避免多次点击重叠
            DOTween.KillAll();
            PlayRewardSequence(rewardDatas);
        }

        protected override void OnClose(bool isShutdown, object userData)
        {
            base.OnClose(isShutdown, userData);
        }
        
        private void PlayRewardSequence(List<RewardData> rewards)
        {
            for (int i = 0; i < rewards.Count && i < rewardItems.Length; i++)
            {
                var data = rewards[i];
                var rewardTf = rewardItems[i];

                // 设置图标
                Image icon = rewardTf.Find("Icon").GetComponent<Image>();
                if (icon != null)
                {
                    GameEntry.Resource.LoadAsset(data.bonusItem.Icon + ".Png", typeof(Sprite),new LoadAssetCallbacks(
                        (assetName, asset, duration, userData) =>
                        {
                            icon.sprite = asset as Sprite;
                            icon.color = Color.white;
                            icon.SetNativeSize();
                        },
                        (assetName, status, errorMessage, userData) =>
                        {
                            Log.Error($"加载图标失败: {assetName}, 错误: {errorMessage}");
                        }));
                }

                rewardTf.localScale = Vector3.zero;
                rewardTf.gameObject.SetActive(true);
                
                //设置数量
                TextMeshProUGUI text = rewardTf.Find("Text_Value").GetComponent<TextMeshProUGUI>();
                text.text = "x" + data.count;
                // 创建动画序列：缩放弹出 + 淡入
                Sequence showSeq = DOTween.Sequence();
                showSeq.Append(rewardTf.DOScale(1f, 0.4f).SetEase(Ease.OutBack).SetDelay(i*0.3f));

                //Join与前面的 rewardTf.DOScale 动画并行执行
                if (icon != null)
                    showSeq.Join(icon.DOFade(1f, 0.3f));
            }
        }

        private void OnCloseButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_back);
            Close();
        }
    }
}


