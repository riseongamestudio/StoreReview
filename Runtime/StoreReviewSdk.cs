using UnityEngine;

namespace RiseOn.StoreReview {
    /// <summary>Asks for a rating with the App Store's and Google Play's own card.</summary>
    public static class StoreReviewSdk {
        internal static IStoreReviewPlatform Platform { get; set; }

        /// <summary>
        /// Asks the store to show its rating card over the game. Call it at a good moment, such as after a win, and never from a button.<br/>
        /// The store decides whether the card shows, and tells neither that nor what the player answered.
        /// </summary>
        public static void Request() {
            if (IsSupported(nameof(Request))) Platform.Request();
        }

        /// <summary>Opens the game's page in the store, where the player can write a review. For a Rate button.</summary>
        public static void OpenStorePage() {
            if (IsSupported(nameof(OpenStorePage))) Platform.OpenStorePage();
        }

        private static bool IsSupported(string method) {
            if (Platform != null) return true;
            Debug.LogWarning($"{nameof(StoreReviewSdk)}.{method} does nothing on {Application.platform}: only Android and iOS have a store to ask.");
            return false;
        }
    }

    internal interface IStoreReviewPlatform {
        void Request();
        void OpenStorePage();
    }
}