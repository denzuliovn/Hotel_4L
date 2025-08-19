import SwiftUI

// MARK: - Room Image Component
private struct RoomImageView: View {
    let roomId: String
    let primaryColor: Color
    
    var body: some View {
        RoundedRectangle(cornerRadius: 12)
            .fill(primaryColor.opacity(0.2))
            .frame(height: 200)
            .overlay(
                VStack {
                    Image(systemName: "photo")
                        .font(.system(size: 40))
                        .foregroundColor(primaryColor)
                    Text(roomId)
                        .foregroundColor(primaryColor)
                }
            )
    }
}

// MARK: - Status Section Component
private struct StatusSectionView: View {
    let status: BookingStatus
    
    var body: some View {
        HStack {
            Text(status.rawValue)
                .font(.subheadline)
                .padding(.horizontal, 12)
                .padding(.vertical, 6)
                .background(Color(hex: status.color).opacity(0.1))
                .foregroundColor(Color(hex: status.color))
                .cornerRadius(8)
            
            Spacer()
        }
        .padding()
        .background(Color.white)
        .cornerRadius(12)
    }
}

// MARK: - Room Details Section Component
private struct RoomDetailsSectionView: View {
    let room: Room
    let primaryColor: Color
    
    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            Text("Thông tin phòng")
                .font(.headline)
            
            DetailRow(title: "Mã phòng", value: room.id)
            if let roomType = room.roomType {
                DetailRow(title: "Loại phòng", value: roomType.displayName)
                DetailRow(title: "Diện tích", value: "\(roomType.area)m²")
                DetailRow(title: "Số người tối đa", value: "\(roomType.maxGuests) người")
            }
        }
        .padding()
        .background(Color.white)
        .cornerRadius(12)
    }
}

// MARK: - Booking Details Section Component
private struct BookingDetailsSectionView: View {
    let booking: BookingHistory
    
    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            Text("Chi tiết đặt phòng")
                .font(.headline)
            
            DetailRow(title: "Ngày nhận phòng", value: booking.checkInDate.formatted(date: .long, time: .omitted))
            DetailRow(title: "Số đêm", value: "\(booking.numberOfNights)")
            if let roomType = booking.room.roomType {
                DetailRow(title: "Giá phòng", value: "\(Int(roomType.price).formattedWithSeparator)đ/đêm")
            }
            DetailRow(title: "Tổng tiền", value: "\(Int(booking.totalPrice).formattedWithSeparator)đ")
        }
        .padding()
        .background(Color.white)
        .cornerRadius(12)
    }
}

// MARK: - Policies Section Component
private struct PoliciesSectionView: View {
    let booking: BookingHistory
    let primaryColor: Color
    
    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            Text("Chính sách")
                .font(.headline)
            
            VStack(spacing: 8) {
                policyRow(icon: "clock", title: "Nhận phòng", detail: "14:00")
                policyRow(icon: "clock", title: "Trả phòng", detail: "12:00")
                if let roomType = booking.room.roomType {
                    policyRow(icon: "creditcard", title: "Đặt cọc", detail: "\(Int(roomType.price * 0.3).formattedWithSeparator)đ")
                }
            }
        }
        .padding()
        .background(Color.white)
        .cornerRadius(12)
    }
    
    private func policyRow(icon: String, title: String, detail: String) -> some View {
        HStack {
            Image(systemName: icon)
                .foregroundColor(primaryColor)
            Text(title)
                .foregroundColor(.gray)
            Spacer()
            Text(detail)
                .foregroundColor(.black)
        }
        .font(.subheadline)
    }
}

// MARK: - Detail Row Component
private struct DetailRow: View {
    let title: String
    let value: String
    
    var body: some View {
        HStack {
            Text(title)
                .foregroundColor(.gray)
            Spacer()
            Text(value)
                .bold()
        }
    }
}

// MARK: - Main View
struct BookingHistoryDetailView: View {
    let booking: Booking
    @StateObject private var viewModel = BookingHistoryViewModel()
    @Environment(\.presentationMode) var presentationMode
    @State private var showingCancelAlert = false
    @State private var isCancelling = false
    let primaryColor = Color(hex: "b8860b")
    
    private var firstBookingDetail: BookingDetail? {
        booking.bookingDetails?.first
    }
    
    var body: some View {
        ScrollView {
            VStack(alignment: .leading, spacing: 20) {
                // Trạng thái đặt phòng
                GroupBox {
                    HStack {
                        Text(viewModel.getStatusText(booking.bookingStatus))
                            .font(.headline)
                            .padding(.horizontal, 12)
                            .padding(.vertical, 6)
                            .background(viewModel.getStatusColor(booking.bookingStatus).opacity(0.2))
                            .foregroundColor(viewModel.getStatusColor(booking.bookingStatus))
                            .cornerRadius(8)
                        Spacer()
                        if booking.paymentStatus {
                            Label("Đã thanh toán", systemImage: "checkmark.circle.fill")
                                .foregroundColor(.green)
                        } else {
                            Label("Chưa thanh toán", systemImage: "exclamationmark.circle.fill")
                                .foregroundColor(.orange)
                        }
                    }
                }
                
                // Thông tin đặt phòng
                GroupBox(label: Text("Thông tin đặt phòng").bold()) {
                    VStack(alignment: .leading, spacing: 12) {
                        DetailRow(title: "Mã đặt phòng", value: booking.id)
                        DetailRow(title: "Thời gian đặt", value: viewModel.getFormattedDate(booking.bookingTime))
                        if let detail = firstBookingDetail {
                            if let room = detail.room {
                                DetailRow(title: "Loại phòng", value: room.roomType?.typeName ?? "Không xác định")
                                DetailRow(title: "Số phòng", value: room.id)
                            }
                            DetailRow(title: "Check-in", value: viewModel.getFormattedDate(detail.checkinDate))
                            DetailRow(title: "Check-out", value: viewModel.getFormattedDate(detail.checkoutDate))
                            DetailRow(title: "Giá mỗi ngày", value: "\(viewModel.getFormattedAmount(detail.pricePerDay))đ")
                        }
                        DetailRow(title: "Tổng tiền", value: "\(viewModel.getFormattedAmount(booking.totalAmount))đ")
                    }
                    .padding(.vertical, 8)
                }
                
                // Thông tin khách hàng
                if let customer = booking.customer {
                    GroupBox(label: Text("Thông tin khách hàng").bold()) {
                        VStack(alignment: .leading, spacing: 12) {
                            DetailRow(title: "Họ tên", value: customer.cName)
                            DetailRow(title: "Email", value: customer.email)
                            DetailRow(title: "Số điện thoại", value: customer.phone)
                            DetailRow(title: "Địa chỉ", value: customer.address)
                        }
                        .padding(.vertical, 8)
                    }
                }
                
                // Nút hủy đặt phòng
                if booking.bookingStatus.lowercased() == "confirmed" {
                    Button(action: {
                        showingCancelAlert = true
                    }) {
                        HStack {
                            Spacer()
                            if isCancelling {
                                ProgressView()
                                    .progressViewStyle(CircularProgressViewStyle(tint: .white))
                            } else {
                                Text("Hủy đặt phòng")
                                    .fontWeight(.semibold)
                            }
                            Spacer()
                        }
                        .padding()
                        .background(Color.red)
                        .foregroundColor(.white)
                        .cornerRadius(10)
                    }
                    .disabled(isCancelling)
                    .padding(.top)
                }
            }
            .padding()
        }
        .navigationTitle("Chi tiết đặt phòng")
        .navigationBarTitleDisplayMode(.inline)
        .alert(isPresented: $showingCancelAlert) {
            Alert(
                title: Text("Xác nhận hủy đặt phòng"),
                message: Text("Bạn có chắc chắn muốn hủy đặt phòng này không?"),
                primaryButton: .destructive(Text("Hủy đặt phòng")) {
                    Task {
                        await cancelBooking()
                    }
                },
                secondaryButton: .cancel(Text("Không"))
            )
        }
    }
    
    private func cancelBooking() async {
        isCancelling = true
        do {
            try await viewModel.cancelBooking(bookingID: booking.id)
            presentationMode.wrappedValue.dismiss()
        } catch {
            print("Error cancelling booking: \(error)")
        }
        isCancelling = false
    }
}

// MARK: - Preview
#Preview {
    NavigationView {
        BookingHistoryDetailView(
            booking: Booking(
                bookingID: "BOOK123",
                bookingTime: Date(),
                totalAmount: 200,
                bookingStatus: "Confirmed",
                paymentStatus: true,
                paymentID: nil,
                customerID: "CUST123",
                employeeID: "EMP123",
                customer: nil,
                employee: nil,
                bookingDetails: nil
            )
        )
    }
} 


