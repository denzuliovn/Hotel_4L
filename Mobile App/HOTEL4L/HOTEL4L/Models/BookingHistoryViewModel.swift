import Foundation
import SwiftUI

@MainActor
class BookingHistoryViewModel: ObservableObject {
    @Published var bookings: [Booking] = []
    @Published var isLoading = false
    @Published var error: Error?
    
    private let service = BookingService.shared
    
    func fetchBookings() async {
        isLoading = true
        error = nil
        
        do {
            bookings = try await service.fetchBookings()
            // Sắp xếp theo thời gian mới nhất
            bookings.sort { $0.bookingTime > $1.bookingTime }
        } catch {
            self.error = error
            print("Error fetching bookings: \(error)")
        }
        
        isLoading = false
    }
    
    func getFormattedDate(_ date: Date) -> String {
        let formatter = DateFormatter()
        formatter.dateStyle = .medium
        formatter.timeStyle = .short
        formatter.locale = Locale(identifier: "vi_VN")
        return formatter.string(from: date)
    }
    
    func getStatusColor(_ status: String) -> Color {
        switch status.lowercased() {
        case "completed":
            return .green
        case "confirmed":
            return .blue
        case "cancelled":
            return .red
        default:
            return .gray
        }
    }
    
    func getStatusText(_ status: String) -> String {
        switch status.lowercased() {
        case "completed":
            return "Đã hoàn thành"
        case "confirmed":
            return "Đã xác nhận"
        case "cancelled":
            return "Đã hủy"
        default:
            return status
        }
    }
    
    func getFormattedAmount(_ amount: Double) -> String {
        let formatter = NumberFormatter()
        formatter.numberStyle = .decimal
        formatter.groupingSeparator = "."
        return formatter.string(from: NSNumber(value: amount)) ?? "\(Int(amount))"
    }
    
    func cancelBooking(bookingID: String) async throws {
        try await service.cancelBooking(bookingID: bookingID)
        // Refresh danh sách sau khi hủy
        await fetchBookings()
    }
} 