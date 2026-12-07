using System;

namespace ChaiWala.Core.Interaction
{
    public interface ITapInputService
    {
        /// <summary>When false, no taps are processed (e.g. during scene transitions).</summary>
        bool IsEnabled { get; set; }

        /// <summary>Raised for every world tap, including taps on empty space, after the target is notified.</summary>
        event Action<TapContext> Tapped;
    }
}
