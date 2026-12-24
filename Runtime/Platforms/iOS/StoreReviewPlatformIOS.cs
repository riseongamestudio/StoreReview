using System.Runtime.InteropServices;
using UnityEngine;

namespace RiseOn.StoreReview.Platforms.IOS {
    /// <summary>StoreKit's rating card.</summary>
    internal sealed class StoreReviewPlatformIOS : IStoreReviewPlatform {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Install() {
            if (Application.platform is RuntimePlatform.IPhonePlayer) StoreReviewSdk.Installed = new StoreReviewPlatformIOS();
        }

        public void Request() { ROStoreReviewRequest(); }

        [DllImport("__Internal")]
        private static extern void ROStoreReviewRequest();
    }
}