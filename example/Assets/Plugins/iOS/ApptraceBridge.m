#import "ApptraceBridge.h"

static NSString * const kUnityEventGameObjName = @"Apptrace";

static NSString * const kCallScriptInstallEvent = @"installEvent";
static NSString * const kCallScriptWakeUpEvent = @"wakeUpEvent";

static NSString * const kCode = @"code";
static NSString * const kMmsg = @"msg";
static NSString * const kParamsData = @"paramsData";

@interface ApptraceBridge ()

@property (nonatomic, assign) BOOL hasInit;

@property (nonatomic, copy) NSString *wakeUpTrace;
@property (nonatomic, assign) BOOL hasGetWakeUp;

@end

@implementation ApptraceBridge

#if defined (__cplusplus)
extern "C" {
#endif
     void _getInstall() {
        [Apptrace getInstall:^(AppInfo * _Nullable appData) {
            if (appData == nil) {
                NSString* ret = [ApptraceBridge _parseToResultDict:-1 msg:@"Extract data fail." paramsData:@""];
                
                [ApptraceBridge _dispatchEventToScript:kCallScriptInstallEvent result:ret];
                
                return;
            }
            
            NSString* ret = [ApptraceBridge _parseToResultDict:200 msg:@"Success" paramsData:appData.paramsData];
            
            [ApptraceBridge _dispatchEventToScript:kCallScriptInstallEvent result:ret];
        } fail:^(NSInteger code, NSString * _Nonnull message) {
            NSString* ret = [ApptraceBridge _parseToResultDict:code msg:message paramsData:@""];
            
            [ApptraceBridge _dispatchEventToScript:kCallScriptInstallEvent result:ret];
        }];
    }
    
    void _registerWakeUp() {
        ApptraceBridge *sharedInstance = [ApptraceBridge shared];
        
        sharedInstance.hasGetWakeUp = YES;
        
        if (sharedInstance.wakeUpTrace != nil && sharedInstance.wakeUpTrace.length > 0) {
            [ApptraceBridge _dispatchEventToScript:kCallScriptWakeUpEvent result:sharedInstance.wakeUpTrace];
            
            sharedInstance.wakeUpTrace = nil;
        }
    }
#if defined (__cplusplus)
}
#endif

+ (ApptraceBridge *)shared {
    static ApptraceBridge *sharedInstance = nil;
    static dispatch_once_t onceToken;
    
    dispatch_once(&onceToken, ^{
        sharedInstance = [[ApptraceBridge alloc] init];
    });
    return sharedInstance;
}

+ (void)startInit {
    ApptraceBridge * sharedInstance = [ApptraceBridge shared];
    
    if (sharedInstance.hasInit) {
        return;
    }
    
    // 把此处的appKey替换为管理平台分配的key
    [Apptrace initWithDelegate:sharedInstance];
    
    sharedInstance.hasInit = YES;
}

+ (void)disableClipboard {
    [Apptrace disableClipboard];
}

+ (BOOL)handleUniversalLink:(NSUserActivity * _Nullable)userActivity {
    return [Apptrace handleUniversalLink:userActivity];
}

#pragma mark - ApptraceDelegate

- (void)handleWakeUp:(AppInfo *)appData {
    if (appData == nil) {
        return;
    }
    
    NSString* ret = [ApptraceBridge _parseToResultDict:200 msg:@"Success" paramsData:appData.paramsData];
    
    ApptraceBridge *sharedInstance = [ApptraceBridge shared];
    
    if (sharedInstance.hasGetWakeUp) {
        [ApptraceBridge _dispatchEventToScript:kCallScriptWakeUpEvent result:ret];
        
        sharedInstance.wakeUpTrace = nil;
    } else {
        sharedInstance.wakeUpTrace = ret;
    }
    
}

#pragma mark - Private

+ (void)_dispatchEventToScript:(NSString *)method result:(NSString *)result {
    UnitySendMessage([kUnityEventGameObjName UTF8String], [method UTF8String], [result UTF8String]);
}

+ (NSString *)_parseToResultDict:(NSInteger)code msg:(NSString *)msg paramsData:(NSString *)paramsData {
    NSMutableDictionary* dict = [[NSMutableDictionary alloc] init];
    dict[kCode] = [NSNumber numberWithInteger:code];
    dict[kMmsg] = msg ?: @"";
    dict[kParamsData] = paramsData ?: @"";
    
    NSError *error;
    NSData *jsonData = [NSJSONSerialization dataWithJSONObject:dict
                                                       options:0
                                                         error:&error];
    if (jsonData != nil) {
        NSString *jsonString = [[NSString alloc] initWithData:jsonData encoding:NSUTF8StringEncoding];
        return jsonString;
    } else {
        return @"";
    }
}

@end
