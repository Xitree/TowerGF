using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityGameFramework.Runtime;
using UnityEngine.UI;
using GameFramework.Event;
using System;
using Flower.Data;
using GameFramework.Resource;
using TMPro;

namespace Flower
{
    public class ItemWeekReward : ItemLogicEx
    {
        public Image itemImg;
        public TextMeshProUGUI dayText;
        public TextMeshProUGUI valueText;
        public GameObject clearObj;
        public GameObject focusObj;

        public void RefreshUI(RewardData rewardData,int index,int curDay,int rewardDay)
        {
            GameEntry.Resource.LoadAsset(rewardData.bonusItem.Icon + ".Png", typeof(Sprite), new LoadAssetCallbacks(
                (assetName, asset, duration, userData) =>
                {
                    itemImg.sprite = asset as Sprite;
                    itemImg.color = Color.white;
                    itemImg.SetNativeSize();
                },
                (assetName, status, errorMessage, userData) =>
                {
                    Log.Error($"加载图标失败: {assetName}, 错误: {errorMessage}");
                }));

            dayText.text = "DAY" + index;

            valueText.text = rewardData.count.ToString();

            bool isClear = index <= curDay;
            clearObj.gameObject.SetActive(isClear);
            
        }
    }
}


