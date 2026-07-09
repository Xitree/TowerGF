using System.Collections.Generic;
using Flower.Data;

namespace Flower
{
    #region 转盘抽奖

    public struct SpinAck
    {
        public int code; //错误码
        public int index; //具体抽到第几个奖品
        public List<RewardData> rewardItems;
    }

    #endregion
    
    #region 七日登录

    public struct LoginWeekAck
    {
        public int code; //错误码
        public int curDay; //现在领取到了第几天
        public int rewardDay; //可以领取到第几天，要比curDay大才行
        public List<RewardData> rewardItems;
    }

    #endregion
}