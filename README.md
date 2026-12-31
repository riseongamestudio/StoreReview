# RiseOn.StoreReview

Asks players to rate the game with the App Store's and Google Play's own rating card, and opens the game's store page for a Rate button.

Package `com.riseon.storereview`, namespace `RiseOn.StoreReview`.

## Contents

- [Requirements](#requirements)
- [Installation](#installation)
- [Overview](#overview)
- [Quick start](#quick-start)
- [Components](#components)
- [Change log](#change-log)
- [License](#license)

## Requirements

| Dependency | Installation | Purpose |
|---|---|---|
| Unity 6000.7.0f1 or newer | Unity Hub | Editor and builds |
| [Odin Inspector](https://odininspector.com) 4.1 | By hand from the Asset Store, before this package | Every RiseOn package requires it |
| `com.riseon.core` | Automatic, RiseOn registry | Results |
| `com.riseon.platform` | Automatic, RiseOn registry | The game's store page, and the Editor's stand-in screens |
| `com.cysharp.unitask` | Automatic, OpenUPM registry | Async API |
| `com.google.external-dependency-manager` | Automatic, OpenUPM registry | Adds Google Play's in-app review library to Android builds |
| `com.unity.modules.androidjni`, `com.unity.modules.uielements` | Automatic, built into Unity | Android bridge and the Editor's stand-in card |

The `ODIN_INSPECTOR_4_1` scripting symbol must be defined.

## Installation

Install Odin Inspector first. Then add this to `Packages/manifest.json`. Keep the registries and packages the project already has.

<!-- riseon:self-install -->
```json
{
  "scopedRegistries": [
    { "name": "RiseOn", "url": "https://upm.riseongamestudio.com", "scopes": ["com.riseon"] },
    { "name": "OpenUPM", "url": "https://package.openupm.com", "scopes": ["com.google", "com.cysharp", "com.annulusgames"] }
  ],
  "dependencies": {
    "com.riseon.storereview": "1.1.1"
  }
}
```
<!-- /riseon:self-install -->

Git: in Package Manager, choose **Add package from git URL** and enter `https://github.com/riseongamestudio/StoreReview.git`. Keep the registries above: the dependencies come from them.

Local: set the dependency to a `file:` path, `"com.riseon.storereview": "file:D:/path/to/StoreReview"`. Keep the registries above: the dependencies come from them.

## Overview

The package has no settings and needs no setup.

| | Android | iOS |
|---|---|---|
| `Request` | Google Play's in-app review | StoreKit's `AppStore.requestReview(in:)` |
| How often the card can show | A quota that Google does not publish; asking again within about a month may show nothing | At most 3 times in 365 days; a player who already rated sees it again only for a new version after 365 days |
| `OpenStorePage` | The game's Google Play page | The game's App Store page, over the game |

`Request` only asks. The store decides whether the card shows, and never tells the game whether it did or what the player answered. Do not make anything wait for a review.

### When to ask

The card shows only a few times a year, so the moment matters more than anything else. When that is depends on the game; the package does not limit it.

| Good | Bad |
|---|---|
| Right after something the player is proud of, once its animation ended | In the middle of a level |
| After enough play to have an opinion | In the first session |
| When nothing else is on the screen | Next to an ad, a purchase or another popup |
| | After a loss or an error |

### Store rules

- Do not call `Request` from a button: the card may not show, and the button would look broken. Use `OpenStorePage` there.
- Do not ask anything first, such as "Do you like the game?" or "Would you give 5 stars?". Google forbids it.
- Do not build a rating popup of your own. Apple rejects it.
- Do not make a review a condition for content or features. Apple rejects that too.

Sources: [Google Play in-app reviews](https://developer.android.com/guide/playcore/in-app-review), [Requesting App Store reviews](https://developer.apple.com/documentation/storekit/requesting-app-store-reviews), [App Review Guidelines](https://developer.apple.com/app-store/review/guidelines/).

### Testing

| Where | What `Request` does |
|---|---|
| Editor | Shows a stand-in of the build target's own card, in the Editor's light or dark theme. It sends nothing |
| iOS build from Xcode | Always shows the card; a rating cannot be submitted |
| TestFlight | Never shows the card |
| Android build from Google Play's internal testing track | Shows the card without the quota |
| Android build installed another way | Shows the card only when the application ID is on a Google Play track and the account got the game from Google Play before |

On Android the card also needs the device's primary account to be the one selected in Google Play, without a review of the game yet.

On iOS, `OpenStorePage` finds the page by the bundle identifier, so it works once the game is on sale. Before that it logs a warning. In the Editor it shows a stand-in of the store page.

## Quick start

```csharp
using RiseOn.StoreReview;
using UnityEngine;

public sealed class WinScreen : MonoBehaviour {
    // After the win animation ended.
    private void OnCelebrated(int level) {
        if (level == 15) StoreReviewSdk.Request();
    }

    // The Rate button in the game's settings.
    public void OnRateClicked() {
        StoreReviewSdk.OpenStorePage();
    }
}
```

## Components

| Component | Purpose |
|---|---|
| `StoreReviewSdk.Request` | Asks the store to show its rating card over the game. |
| `StoreReviewSdk.OpenStorePage` | Opens the game's page in the store. |

On other platforms both only log a warning.

## Change log

See [CHANGELOG.md](CHANGELOG.md).

## License

MIT; see [LICENSE.md](LICENSE.md).

The Editor card follows the supplied iOS 26 rating capture and [Google's published in-app review flow](https://developer.android.com/guide/playcore/in-app-review). All ratings remain simulated.
