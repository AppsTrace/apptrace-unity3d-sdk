using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace cn.apptrace.unity
{
    public class Apptrace : MonoBehaviour
    {

        public delegate void ApptraceDelegate(ApptraceAppData appData);

        private static bool hasAwakeInit;
        private static Apptrace instance;
        private static IApptrace apptraceImpl;
        private static event ApptraceDelegate cacheInstallDelegate;
        private static event ApptraceDelegate cacheWakeupDelegate;


        private void Awake()
        {
            if (!hasAwakeInit)
            {
#if UNITY_EDITOR
                apptraceImpl = new NotSupportApptraceImpl();
#elif UNITY_ANDROID
                apptraceImpl = new AndroidApptraceImpl();
#elif UNITY_IPHONE
                apptraceImpl = new IOSApptraceImpl();
#else
                apptraceImpl = new NotSupportApptraceImpl();
#endif
                hasAwakeInit = true;
            }
            if (instance != null)
            {
                Destroy(instance);
            }
            instance = this;
            DontDestroyOnLoad(instance);
        }

        public void RegisterWakeUp(ApptraceDelegate apptraceDelegate)
        {
            cacheWakeupDelegate = apptraceDelegate;
            if (apptraceImpl != null)
            {
                apptraceImpl.registerWakeUp();
            }
        }

        public void GetInstall(ApptraceDelegate apptraceDelegate)
        {
            cacheInstallDelegate = apptraceDelegate;
            if (apptraceImpl != null)
            {
                apptraceImpl.getInstall();
            }
        }

        public void installEvent(string appDataJson)
        {
            Debug.Log("Apptrace Mono installEvent: " + appDataJson);

            if (cacheInstallDelegate == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(appDataJson))
            {
                return;
            }

            ApptraceAppData appData = JsonUtility.FromJson<ApptraceAppData>(appDataJson);
            cacheInstallDelegate(appData);
        }

        public void wakeUpEvent(string appDataJson)
        {
            Debug.Log("Apptrace Mono wakeUpEvent: " + appDataJson);

            if (cacheWakeupDelegate == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(appDataJson))
            {
                return;
            }
            ApptraceAppData appData = JsonUtility.FromJson<ApptraceAppData>(appDataJson);
            cacheWakeupDelegate(appData);
        }
    }
}

