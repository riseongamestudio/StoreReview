using System;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using RiseOn.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace RiseOn.StoreReview.Platforms.IOS {
    /// <summary>StoreKit's rating card, and the game's App Store page.</summary>
    internal sealed class StoreReviewPlatformIOS : IStoreReviewPlatform {
        private const int Timeout = 15;

        private long appId;
        private bool opening;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Install() {
            if (Application.platform is RuntimePlatform.IPhonePlayer) StoreReviewSdk.Platform = new StoreReviewPlatformIOS();
        }

        public void Request() { ROStoreReviewRequest(); }

        public void OpenStorePage() {
            if (!opening) Open().Forget();
        }

        private async UniTaskVoid Open() {
            opening = true;
            try {
                // The player's region first. Without a region Apple looks in the United States only.
                if (appId == 0) appId = await Find(ROStoreReviewRegion());
                if (appId == 0) appId = await Find(null);
                if (appId == 0) {
                    Debug.LogWarning($"{nameof(StoreReviewSdk)}: the App Store does not list {Application.identifier} yet.");
                    return;
                }
                PlannedLeave.Next();
                Application.OpenURL($"https://apps.apple.com/app/id{appId}?action=write-review");
            } catch (UnityWebRequestException error) {
                Debug.LogWarning($"{nameof(StoreReviewSdk)}: the App Store did not answer: {error.Error}");
            } finally {
                opening = false;
            }
        }

        // Apple's public lookup gives the App Store ID, so no project has to enter it. 0 when the game is not listed.
        private static async UniTask<long> Find(string region) {
            using var request = UnityWebRequest.Get($"https://itunes.apple.com/lookup?bundleId={Uri.EscapeDataString(Application.identifier)}{(string.IsNullOrEmpty(region) ? "" : "&country=" + region)}");
            request.timeout = Timeout;
            await request.SendWebRequest();
            return JsonUtility.FromJson<Lookup>(request.downloadHandler.text)?.results is { Length: > 0 } results ? results[0].trackId : 0;
        }

        // Named by Apple.
        [Serializable]
        private sealed class Lookup {
            public Listing[] results;
        }

        [Serializable]
        private sealed class Listing {
            public long trackId;
        }

        [DllImport("__Internal")]
        private static extern void ROStoreReviewRequest();

        // The marshaller frees the returned string.
        [DllImport("__Internal")]
        private static extern string ROStoreReviewRegion();
    }
}