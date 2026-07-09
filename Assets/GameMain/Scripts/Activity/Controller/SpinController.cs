using System;
using UnityGameFramework.Runtime;

namespace Flower
{
    public class SpinController : BaseController<SpinController>
    {
        public void Spin(int times,Action<SpinAck> func)
        {
            SpinAck ack = TestServer.Instance.ReqSpinIndex(times);
            if (ack.code == 0)
            {
                func(ack);
            }
            else
            {
                Log.Error("转盘抽奖，Errcode '{0}' ", ack.code);
            }
            
        }
    }
}