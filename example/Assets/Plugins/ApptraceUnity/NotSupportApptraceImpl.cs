using UnityEngine;

namespace cn.apptrace.unity
{
    public class NotSupportApptraceImpl : IApptrace
    {
        public override void getInstall()
        {
            Debug.Log("Apptrace does not currently support current platform.");
        }

        public override void registerWakeUp()
        {
            Debug.Log("Apptrace does not currently support current platform.");
        }
    }
}
