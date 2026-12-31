#import <UIKit/UIKit.h>
#import <GoogleMobileAds/GoogleMobileAds.h>
#import <UserMessagingPlatform/UserMessagingPlatform.h>

// Test inventory only. No remotely supplied unit IDs.
static NSString *const RewardID=@"ca-app-pub-3940256099942544/1712485313";
static NSString *const InterID=@"ca-app-pub-3940256099942544/4411468910";
static UIViewController *Presenter() {
    for(UIScene *scene in UIApplication.sharedApplication.connectedScenes) {
        if(scene.activationState!=UISceneActivationStateForegroundActive || ![scene isKindOfClass:UIWindowScene.class]) continue;
        for(UIWindow *w in ((UIWindowScene *)scene).windows) if(w.isKeyWindow) return w.rootViewController;
    }
    return nil;
}
@interface PGAdDriver:NSObject<GADFullScreenContentDelegate>
@property(nonatomic,strong) GADRewardedAd *reward;
@property(nonatomic,strong) GADInterstitialAd *inter;
@property(nonatomic,strong) NSMutableArray<NSNumber *> *events;
@property(nonatomic) int ticket;
@property(nonatomic) BOOL initialized;
@property(nonatomic) int epoch;
@end
@implementation PGAdDriver
-(instancetype)init{if((self=[super init]))_events=[NSMutableArray new];return self;}
-(void)adWillPresentFullScreenContent:(id<GADFullScreenPresentingAd>)ad{[_events addObject:@(_ticket*10+1)];}
-(void)adDidDismissFullScreenContent:(id<GADFullScreenPresentingAd>)ad{[_events addObject:@(_ticket*10+3)];}
-(void)ad:(id<GADFullScreenPresentingAd>)ad didFailToPresentFullScreenContentWithError:(NSError *)error{[_events addObject:@(_ticket*10+4)];}
@end
static PGAdDriver *driver;
extern "C" void PGEnable(int enable){
    if(!driver)driver=[PGAdDriver new];
    int epoch=++driver.epoch;
    driver.initialized=NO;driver.reward=nil;driver.inter=nil;
    if(!enable)return;
    [UMPConsentInformation.sharedInstance requestConsentInfoUpdateWithParameters:nil completionHandler:^(NSError *err){
        if(driver.epoch!=epoch)return;
        if(err){[driver.events addObject:@6];return;}
        [UMPConsentForm loadAndPresentIfRequiredFromViewController:Presenter() completionHandler:^(NSError *error){
            if(driver.epoch!=epoch)return;
            if(error||!UMPConsentInformation.sharedInstance.canRequestAds){[driver.events addObject:@6];return;}
            [GADMobileAds.sharedInstance startWithCompletionHandler:^(GADInitializationStatus *result){
                if(driver.epoch==epoch){driver.initialized=YES;[driver.events addObject:@5];}
            }];
        }];
    }];
}
extern "C" void PGConsent(){
    [UMPConsentForm presentPrivacyOptionsFormFromViewController:Presenter() completionHandler:^(NSError *error){
        [driver.events addObject:@6];
    }];
}
extern "C" int PGNeedsConsent(){return UMPConsentInformation.sharedInstance.privacyOptionsRequirementStatus==UMPPrivacyOptionsRequirementStatusRequired;}
extern "C" int PGEvent(){
    NSNumber *x=driver.events.firstObject;if(!x)return 0;
    [driver.events removeObjectAtIndex:0];return x.intValue;
}
extern "C" void PGLoad(int reward,int ticket) {
    int epoch=driver.epoch;
    if(!driver.initialized||!UMPConsentInformation.sharedInstance.canRequestAds){[driver.events addObject:@(ticket*10+8)];return;}
    GADRequest *req=[GADRequest request];
    GADExtras *extra=[GADExtras new];extra.additionalParameters=@{@"npa":@"1"};[req registerAdNetworkExtras:extra];
    if(reward){
        [GADRewardedAd loadWithAdUnitID:RewardID request:req completionHandler:^(GADRewardedAd *ad,NSError *error){
            if(driver.epoch!=epoch)return;
            driver.reward=ad;[driver.events addObject:@(ticket*10+(ad?7:8))];
        }];
    }else{
        [GADInterstitialAd loadWithAdUnitID:InterID request:req completionHandler:^(GADInterstitialAd *ad,NSError *error){
            if(driver.epoch!=epoch)return;
            driver.inter=ad;[driver.events addObject:@(ticket*10+(ad?7:8))];
        }];
    }
}
extern "C" int PGShow(int reward,int ticket){
    UIViewController *vc=Presenter();
    if(!vc||vc.presentedViewController||!driver.initialized||!UMPConsentInformation.sharedInstance.canRequestAds)return 0;
    driver.ticket=ticket;
    if(reward){
        GADRewardedAd *ad=driver.reward;driver.reward=nil;
        if(![ad canPresentFromRootViewController:vc error:nil])return 0;
        ad.fullScreenContentDelegate=driver;
        [ad presentFromRootViewController:vc userDidEarnRewardHandler:^{[driver.events addObject:@(ticket*10+2)];}];
    }else{
        GADInterstitialAd *ad=driver.inter;driver.inter=nil;
        if(![ad canPresentFromRootViewController:vc error:nil])return 0;
        ad.fullScreenContentDelegate=driver;
        [ad presentFromRootViewController:vc];
    }
    return 1;
}
