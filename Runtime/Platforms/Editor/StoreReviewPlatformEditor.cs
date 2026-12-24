using Cysharp.Threading.Tasks;
using UnityEngine;

namespace RiseOn.StoreReview.Platforms.Editor {
    /// <summary>Shows the build target's rating card in Play mode, every time the game asks; the stores show theirs far less often.</summary>
    internal sealed class StoreReviewPlatformEditor : IStoreReviewPlatform {
        private bool showing;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Install() { StoreReviewSdk.Installed = new StoreReviewPlatformEditor(); }

        public void Request() {
            // Nobody can answer in batch mode.
            if (!showing && !Application.isBatchMode) Show().Forget();
        }

        private async UniTaskVoid Show() {
            showing = true;
            await new RatingStandIn().ShowAsync();
            showing = false;
        }
    }
}