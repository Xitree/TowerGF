using System;
using UnityGameFramework.Runtime;

namespace Flower
{
    public class LoginWeekController : BaseController<LoginWeekController>
    {
        private LoginWeekAck _loginWeekAck;
        public void GetLoginWeekData(Action<LoginWeekAck> func)
        {
            LoginWeekAck ack = TestServer.Instance.ReqLoginWeekData();
            if (ack.code == 0)
            {
                func(ack);
            }
            else
            {
                Log.Error("七日登录，Errcode '{0}' ", ack.code);
            }
            
        }
    }
}