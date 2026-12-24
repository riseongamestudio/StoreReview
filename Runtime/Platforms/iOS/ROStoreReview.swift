import StoreKit
import UIKit

@_cdecl("ROStoreReviewRequest")
public func ROStoreReviewRequest() {
    DispatchQueue.main.async {
        guard let scene = UIApplication.shared.connectedScenes.compactMap({ $0 as? UIWindowScene }).first else { return }
        AppStore.requestReview(in: scene)
    }
}

/// The caller frees the result.
@_cdecl("ROStoreReviewRegion")
public func ROStoreReviewRegion() -> UnsafeMutablePointer<CChar>? {
    guard let region = (Locale.current as NSLocale).object(forKey: .countryCode) as? String else { return nil }
    return strdup(region)
}
