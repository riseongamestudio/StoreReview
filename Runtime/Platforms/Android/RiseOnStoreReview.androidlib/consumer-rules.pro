# Unity reaches these Java members and the proxy callback by name through JNI.
-keep class com.riseon.storereview.PlayReview { public static *; }
-keep interface com.riseon.storereview.PlayReview$Listener { *; }
