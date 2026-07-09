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
    public class UILoginWeekForm : UGuiFormEx
    {
        public Image item7Img;
        public TextMeshProUGUI day7Text;
        public TextMeshProUGUI value7Text;
        public GameObject clearObj;
        public Button closeButton;
        private LoginWeekAck loginWeekData;
        public ItemWeekReward[] itemWeeks;
        protected override void OnInit(object userData)
        {
            base.OnInit(userData);
            closeButton.onClick.AddListener(OnCloseButtonClick);
            loginWeekData = (LoginWeekAck)userData;
            for (int i = 0; i < 6; i++)
            {
                itemWeeks[i].RefreshUI(loginWeekData.rewardItems[i],i+1,loginWeekData.curDay,loginWeekData.rewardDay);
            }
        }
        
        protected override void OnOpen(object userData)
        {
            base.OnOpen(userData);
        }
        
        protected override void OnClose(bool isShutdown, object userData)
        {
            base.OnClose(isShutdown, userData);
        }
        
        private void OnCloseButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_back);
            Close();
        }
    }
}


