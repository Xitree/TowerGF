using System;
using System.Collections.Generic;
using Flower.Data;

namespace Flower
{
    public class TestServer
    {
        
        private static TestServer instance;
        //保护构造函数，保证单例只能在内部创建
        private TestServer() { }
        public static TestServer Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new TestServer();
                }
                return instance;
            }
        }
        
        //统统默认code=0是正常的，其他的错误码再根据具体业务来定
        
        #region 转盘抽奖
        /// <summary>
        /// 根据第几次抽奖，返回具体抽到啥
        /// </summary>
        /// <param name="times"></param>
        /// <returns></returns>
        public SpinAck ReqSpinIndex(int times)
        {
            //这是服务器逻辑了，我们只是模拟，实际应该是策划给出具体的随机需求，服务器去算，客户端只需要去请求次数得到结果即可
            //以后就不做赘述了
            int randomValue = UnityEngine.Random.Range(1, 9);
            SpinAck ack= new SpinAck { code = 0, index = randomValue };
            ack.rewardItems = new List<RewardData>();
            for (int i = 1; i < 3; i++)
            {
                DRBonusItem itemData = GameEntry.Data.GetData<Data.BonusItem>().GetBonusItemData(i);
                RewardData data = new RewardData();
                data.bonusItem = itemData;
                data.count = UnityEngine.Random.Range(1,100);
                ack.rewardItems.Add(data);
            }
            
            return ack;
        }

        #endregion
        
        
        #region 七日登录
        /// <summary>
        /// 七日登录奖励数据
        /// </summary>
        /// <returns></returns>
        public LoginWeekAck ReqLoginWeekData()
        {
            LoginWeekAck ack;
            ack.code = 0;
            ack.curDay = 1;
            ack.rewardDay = 3;
            ack.rewardItems = new List<RewardData>();
            for (int i = 1; i <= 7; i++)
            {
                DRBonusItem itemData = GameEntry.Data.GetData<Data.BonusItem>().GetBonusItemData(i);
                RewardData data = new RewardData();
                data.bonusItem = itemData;
                data.count = UnityEngine.Random.Range(1,100);
                ack.rewardItems.Add(data);
            }
            
            return ack;
        }

        #endregion
    }
}