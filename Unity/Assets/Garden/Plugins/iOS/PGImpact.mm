#import <UIKit/UIKit.h>
extern "C" int PGPowerState() {
    NSProcessInfo *info=[NSProcessInfo processInfo];
    return (info.lowPowerModeEnabled?10:0)+(int)info.thermalState;
}
extern "C" int PGRunBenchmark() {
    return [[NSProcessInfo processInfo].arguments containsObject:@"-GrovePerf"];
}
extern "C" void PGImpact(int type) {
    dispatch_async(dispatch_get_main_queue(), ^{
        static UIImpactFeedbackGenerator *light, *medium;
        static UINotificationFeedbackGenerator *status;
        if (!light) {
            light = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight];
            medium = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleMedium];
            status = [UINotificationFeedbackGenerator new];
        }
        if(type==4) [status notificationOccurred:UINotificationFeedbackTypeSuccess];
        else if(type==3) [medium impactOccurredWithIntensity:0.85];
        else [light impactOccurredWithIntensity:type==2?0.55:0.35];
    });
}
