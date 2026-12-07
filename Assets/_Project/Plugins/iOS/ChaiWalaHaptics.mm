// Native iOS haptics for IosHapticsDriver. Style values must match IosHapticsDriver.cs.
#import <UIKit/UIKit.h>

static UIImpactFeedbackGenerator *ChaiWala_Generator(int style)
{
    static UIImpactFeedbackGenerator *light;
    static UIImpactFeedbackGenerator *medium;
    static UIImpactFeedbackGenerator *heavy;

    switch (style)
    {
        case 0:
            if (!light) light = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight];
            return light;
        case 1:
            if (!medium) medium = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleMedium];
            return medium;
        case 2:
            if (!heavy) heavy = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleHeavy];
            return heavy;
        default:
            return nil;
    }
}

extern "C" void ChaiWala_PlayImpactHaptic(int style)
{
    UIImpactFeedbackGenerator *generator = ChaiWala_Generator(style);
    [generator impactOccurred];
    // Keeps the Taptic Engine warm so the next pulse has minimal latency.
    [generator prepare];
}
