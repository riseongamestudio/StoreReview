import StoreKit
import UIKit

@_cdecl("ROStoreReviewRequest")
public func ROStoreReviewRequest() {
    DispatchQueue.main.async {
        guard let scene = UIApplication.shared.connectedScenes.compactMap({ $0 as? UIWindowScene }).first else { return }
        AppStore.requestReview(in: scene)
    }
}
