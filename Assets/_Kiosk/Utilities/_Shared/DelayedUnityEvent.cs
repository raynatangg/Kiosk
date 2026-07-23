using System;
using UnityEngine.Events;

namespace Petronas.Kiosk.Utilities
{
    [Serializable]
    public struct DelayedUnityEvent
    {
        public float Delay; // Adds a delay before invoking the UnityEvent
        public UnityEvent Event;
    }
}
