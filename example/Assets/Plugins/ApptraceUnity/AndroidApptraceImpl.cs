using UnityEngine;

namespace cn.apptrace.unity
{
#if UNITY_ANDROID
    public class AndroidApptraceImpl : IApptrace
    {
        private AndroidJavaClass apptraceWrapperClass;

        public AndroidApptraceImpl()
        {
            apptraceWrapperClass = new AndroidJavaClass("cn.apptrace.unity.ApptraceBridge");
        }

        public override void getInstall()
        {
            apptraceWrapperClass.CallStatic("getInstall");
        }

        public override void registerWakeUp()
        {
            apptraceWrapperClass.CallStatic("registerWakeUp");
        }
    }
#endif
}

