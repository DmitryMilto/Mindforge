//
//  InAppMController.m
//  
//
//  Created by severex_st_un_06_21_01 on 17.08.23.
//

#import <Foundation/Foundation.h>
#import "FIRInAppMessaging.h"

@interface InAppMController : NSObject
@end

@implementation InAppMController

void set_in_app_messaging_enabled(bool isEnabled)
{
    if(isEnabled == false)
    {
        [FIRInAppMessaging inAppMessaging].messageDisplaySuppressed = YES;
    }
    else
    {
        [FIRInAppMessaging inAppMessaging].messageDisplaySuppressed = NO;
    }
}

@end
