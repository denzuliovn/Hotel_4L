import Foundation
import SwiftUI

@MainActor
class BookingViewModel: ObservableObject {
    @Published var isLoading = false
    @Published var error: Error?
    @Published var bookingSuccess = false
    
    // Thông tin đặt phòng
    @Published var checkInDate = Date()
    @Published var checkOutDate = Date().addingTimeInterval(24 * 60 * 60)
    
    // Thông tin khách hàng
    @Published var customerName = ""
    @Published var gender = "Male"
    @Published var email = ""
    @Published var phone = ""
    @Published var address = ""
    @Published var idCard = ""
    @Published var dateOfBirth = Date()
    
    private let service = BookingService.shared
    private let authManager = AuthManager.shared
    
    var isFormValid: Bool {
        !customerName.isEmpty &&
        !email.isEmpty &&
        !phone.isEmpty &&
        !address.isEmpty &&
        !idCard.isEmpty &&
        checkOutDate > checkInDate
    }
    
    func createBooking(roomID: String, pricePerDay: Double) async {
        guard isFormValid else {
            error = NSError(domain: "", code: 0, userInfo: [NSLocalizedDescriptionKey: "Vui lòng điền đầy đủ thông tin"])
            return
        }
        
        isLoading = true
        error = nil
        
        do {
            // 1. Cập nhật thông tin khách hàng nếu cần
            if let customerID = authManager.currentUser?.id {
                let customerRequest = CustomerRequest(
                    cName: customerName,
                    gender: gender,
                    email: email,
                    dob: dateOfBirth,
                    phone: phone,
                    address: address,
                    idCard: idCard
                )
                try await service.updateCustomer(customerRequest, customerID: customerID)
            }
            
            // 2. Tạo booking request
            let bookingRequest = BookingRequest(
                customerID: authManager.currentUser?.id ?? "",
                roomID: roomID,
                checkIn: checkInDate,
                checkOut: checkOutDate,
                pricePerDay: pricePerDay
            )
            
            // 3. Gọi API tạo booking
            let _ = try await service.createBooking(request: bookingRequest)
            bookingSuccess = true
            
        } catch {
            self.error = error
            print("Error creating booking: \(error)")
        }
        
        isLoading = false
    }
    
    func loadCurrentUserInfo() {
        if let user = authManager.currentUser {
            customerName = user.name
            email = user.email
            // Các thông tin khác sẽ được load từ API nếu cần
        }
    }
} 