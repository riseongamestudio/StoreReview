using System;
using RiseOn.Core;
using UnityEngine;
using UnityEngine.Scripting;

namespace RiseOn.StoreReview.Platforms.Android {
    /// <summary>Google Play's in-app review, through this package's own Java bridge.</summary>
    internal sealed class StoreReviewPlatformAndroid : IStoreReviewPlatform {
        private const string BridgeClass = "com.riseon.storereview.PlayReview";

        private static AndroidJavaObject Activity {
            get {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                return player.GetStatic<AndroidJavaObject>("currentActivity");
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Install() {
            if (Application.platform is RuntimePlatform.Android) StoreReviewSdk.Platform = new StoreReviewPlatformAndroid();
        }

        public void Request() {
            using var bridge   = new AndroidJavaClass(BridgeClass);
            using var activity = Activity;
            // The card is a screen of Google Play over the game.
            bridge.CallStatic("request", activity, new Listener(PlannedLeave.Begin()));
        }

        public void OpenStorePage() {
            PlannedLeave.Next();
            using var bridge   = new AndroidJavaClass(BridgeClass);
            using var activity = Activity;
            if (!bridge.CallStatic<bool>("openStorePage", activity)) Debug.LogWarning($"{nameof(StoreReviewSdk)}: this device has no app that opens the game's Google Play page.");
        }

        [Preserve]
        private sealed class Listener : AndroidJavaProxy {
            private readonly IDisposable leave;

            public Listener(IDisposable leave) : base(BridgeClass + "$Listener") {
                this.leave = leave;
            }

            // Called by name from Java, on Android's UI thread. Google Play reports no error when it chooses not to show the card.
            [Preserve]
            public void onDone(string error) {
                leave.Dispose();
                if (!string.IsNullOrEmpty(error)) Debug.LogWarning($"{nameof(StoreReviewSdk)}: Google Play could not ask for a review: {error}");
            }
        }
    }
}