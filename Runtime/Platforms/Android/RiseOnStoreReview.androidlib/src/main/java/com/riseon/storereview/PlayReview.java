package com.riseon.storereview;

import android.app.Activity;
import android.content.ActivityNotFoundException;
import android.content.Intent;
import android.net.Uri;

import com.google.android.play.core.review.ReviewManager;
import com.google.android.play.core.review.ReviewManagerFactory;

/** Google Play's in-app review for the C# side. */
public final class PlayReview {
    public interface Listener {
        /** Once per request, on the UI thread: the card closed or was never shown. Null when nothing failed. */
        void onDone(String error);
    }

    private PlayReview() { }

    public static void request(final Activity activity, final Listener listener) {
        activity.runOnUiThread(() -> {
            try {
                ReviewManager manager = ReviewManagerFactory.create(activity);
                manager.requestReviewFlow()
                        .addOnSuccessListener(info -> manager.launchReviewFlow(activity, info)
                                .addOnCompleteListener(flow -> listener.onDone(flow.isSuccessful() ? null : message(flow.getException()))))
                        .addOnFailureListener(error -> listener.onDone(message(error)));
            } catch (RuntimeException error) {
                listener.onDone(message(error));
            }
        });
    }

    private static String message(Exception error) {
        return error == null || error.getMessage() == null ? "unknown error" : error.getMessage();
    }

    /** False when nothing on the device opens the page. */
    public static boolean openStorePage(final Activity activity) {
        Uri page = Uri.parse("https://play.google.com/store/apps/details?id=" + activity.getPackageName());
        // Google Play by name, so a phone with several stores or browsers does not ask the player which one to use.
        return open(activity, new Intent(Intent.ACTION_VIEW, page).setPackage("com.android.vending"))
                || open(activity, new Intent(Intent.ACTION_VIEW, page));
    }

    private static boolean open(Activity activity, Intent intent) {
        try {
            activity.startActivity(intent);
            return true;
        } catch (ActivityNotFoundException error) {
            return false;
        }
    }
}
