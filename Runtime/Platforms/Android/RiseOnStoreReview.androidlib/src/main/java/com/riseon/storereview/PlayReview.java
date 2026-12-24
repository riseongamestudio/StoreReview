package com.riseon.storereview;

import android.app.Activity;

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
}
