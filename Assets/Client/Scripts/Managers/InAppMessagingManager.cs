using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class InAppMessagingManager 
{
#if UNITY_IOS
    private const string DLL_IMPORT_NAME = "__Internal";
    [DllImport(DLL_IMPORT_NAME)]
    private static extern void set_in_app_messaging_enabled(bool isEnabled);
#endif
    
    public static void SetInAppMEnabled(bool isEnabled)
    {
        #if !UNITY_EDITOR
        
#if UNITY_IOS 
        set_in_app_messaging_enabled(isEnabled);
#endif

#endif
    }
}
