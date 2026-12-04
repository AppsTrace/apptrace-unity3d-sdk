#include "PluginBase/AppDelegateListener.h"
#import "UnityAppController.h"
#import "ApptraceBridge.h"

@interface ApptraceController : UnityAppController<AppDelegateListener>

@end

IMPL_APP_CONTROLLER_SUBCLASS(ApptraceController)

@implementation ApptraceController

-(BOOL)application:(UIApplication *)application didFinishLaunchingWithOptions:(NSDictionary *)launchOptions{
    UnityRegisterAppDelegateListener(self);
    [super application:application didFinishLaunchingWithOptions:launchOptions];
    
    // 初始化sdk
    [ApptraceBridge startInit];
    
    return YES;
}

// UniversalLink
- (BOOL)application:(UIApplication *)application continueUserActivity:(NSUserActivity *)userActivity restorationHandler:(void (^)(NSArray<id<UIUserActivityRestoring>> * _Nullable))restorationHandler {
    if ([super respondsToSelector:@selector(application:continueUserActivity:restorationHandler:)]
        ) {
        [super application:application continueUserActivity:userActivity restorationHandler:restorationHandler];
    }
    
    [ApptraceBridge handleUniversalLink:userActivity];
    
    return YES;
}

@end
