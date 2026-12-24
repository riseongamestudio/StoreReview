using RiseOn.Core.PlatformKit;
using UnityEngine;

namespace RiseOn.StoreReview.Platforms.Editor {
    /// <summary>Shows where the game asks, in Play mode.</summary>
    internal sealed class StoreReviewPlatformEditor : IStoreReviewPlatform {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Install() { StoreReviewSdk.Platform = new StoreReviewPlatformEditor(); }

        public void Request() { Show("Rating card", "On a device the store may show its rating card now. It decides on its own whether to."); }
        public void OpenStorePage() { Show("Store page", "On a device the game's store page opens now."); }

        private static void Show(string title, string message) {
            PlatformAlert.Show(new PlatformAlertRequest(title, message, new[] { new PlatformAlertAction("OK") }));
        }
    }
}