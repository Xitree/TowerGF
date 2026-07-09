using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

namespace Flower
{
    public class UIMainMenuForm : UGuiFormEx
    {
        public Button levelSelectButton;
        public Button optionButton;
        public Button spinButton;
        public Button loginWeekButton;
        public Button bagButton;
        public Button shopButton;
        public Button battlePassButton;
        private TimeTaskDelegate playAnimation;
        
        protected override void OnInit(object userData)
        {
            base.OnInit(userData);
            Animator jiAnimator = GameObject.Find("ji_02").transform.GetComponent<Animator>();
            jiAnimator.Play("Cheer");
            levelSelectButton.onClick.AddListener(OnLevelSelectButtonClick);
            optionButton.onClick.AddListener(OnOptionButtonClick);
            spinButton.onClick.AddListener(OnSpinButtonClick);
            loginWeekButton.onClick.AddListener(OnLoginWeekButtonClick);
            bagButton.onClick.AddListener(OnBagButtonClick);
            shopButton.onClick.AddListener(OnShopButtonClick);
            battlePassButton.onClick.AddListener(OnBattlePassButtonClick);
            playAnimation = () =>
            {
                jiAnimator.Play("Cheer");
            };
            GameEntry.Time.AddTask(3,true, playAnimation);
        }

        protected override void OnOpen(object userData)
        {
            base.OnOpen(userData);

        }

        protected override void OnClose(bool isShutdown, object userData)
        {
            base.OnClose(isShutdown, userData);
            GameEntry.Time.RemoveTask(playAnimation);
        }

        private void OnLevelSelectButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_forward);
            GameEntry.UI.OpenUIForm(EnumUIForm.UILevelSelectForm);
        }

        private void OnOptionButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_forward);
            GameEntry.UI.OpenUIForm(EnumUIForm.UIOptionsForm);
        }

        private void OnQuitButtonClick()
        {
            UnityGameFramework.Runtime.GameEntry.Shutdown(ShutdownType.Quit);
        }
        
        private void OnSpinButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_forward);
            GameEntry.UI.OpenUIForm(EnumUIForm.UISpinForm);
        }
        
        private void OnLoginWeekButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_forward);
            LoginWeekController.GetInstance().GetLoginWeekData((LoginWeekAck ack) =>
            {
                if (ack.code == 0)
                {
                    GameEntry.UI.OpenUIForm(EnumUIForm.UILoginWeekForm,ack);
                }
            });
        }

        private void OnBagButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_forward);
            GameEntry.UI.OpenUIForm(EnumUIForm.UIBagForm);
        }
        
        private void OnShopButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_forward);
            GameEntry.UI.OpenUIForm(EnumUIForm.UIShopForm);
        }
        
        private void OnBattlePassButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_forward);
            GameEntry.UI.OpenUIForm(EnumUIForm.UIBattlePassForm);
        }
        

    }
}


