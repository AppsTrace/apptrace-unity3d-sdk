using System.Runtime.InteropServices;
using UnityEngine;

namespace cn.apptrace.unity
{
#if UNITY_IPHONE
    public class IOSApptraceImpl : IApptrace
    {
        [DllImport("__Internal")]
        private static extern void _getInstall();

        [DllImport("__Internal")]
        private static extern void _registerWakeUp();


        public override void getInstall()
        {
            _getInstall();
        }

        public override void registerWakeUp()
        {
            _registerWakeUp();
        }
    }
#endif
}
