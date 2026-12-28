using System;
using System.Collections.Generic;
using System.Text;

namespace chatbot_wpf.Models
{
    public enum Intent
    {
        Greeting,
        HowAreYou,
        Purpose,
        Capabilities,
        PasswordTip,
        PhishingTip,
        ScamTip,
        PrivacyTip,
        SafeBrowsingTip,
        MultifactorTip,
        MalwareTip,
        DeviceSecurityTip,
        BreachTip,
        SocialEngineeringTip,
        BackupTip,
        Exit,
        Empty,
        Unknown
    }
}
