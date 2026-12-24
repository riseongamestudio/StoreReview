using Cysharp.Threading.Tasks;
using RiseOn.Platform;
using UnityEngine;

namespace RiseOn.StoreReview {
    /// <summary>Asks for a rating with the App Store's and Google Play's own card.</summary>
    public static class StoreReviewSdk {
        internal static IStoreReviewPlatform Installed { get; set; }

        /// <summary>
        /// Asks the store to show its rating card over the game. Call it at a good moment, such as after a win, and never from a button.<br/>
        /// The store decides whether the card shows, and tells neither that nor what the player answered.
        /// </summary>
        public static void Request() {
            if (Installed != null) Installed.Request();
            else Debug.LogWarning($"{nameof(StoreReviewSdk)}.{nameof(Request)} does nothing on {Application.platform}: only Android and iOS have a store to ask.");
        }

        /// <summary>Opens the game's page in the store, over the game on iOS, where the player can rate it and write a review. For a Rate button.</summary>
        public static void OpenStorePage() {
            Open().Forget();

            static async UniTaskVoid Open() {
                var page = await PlatformSdk.OpenStorePageAsync();
                if (!page.IsSuccess) Debug.LogWarning($"{nameof(StoreReviewSdk)}: {page.Error.Message}");
            }
        }
    }

    internal interface IStoreReviewPlatform {
        void Request();
    }
}