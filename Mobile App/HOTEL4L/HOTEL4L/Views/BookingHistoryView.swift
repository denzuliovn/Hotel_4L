import SwiftUI

// Singleton class to manage booking history
class BookingHistoryManager: ObservableObject {
    static let shared = BookingHistoryManager()
    
    @Published var bookings: [BookingHistory]
    
    private init() {
        // Initialize bookings first with empty array
        self.bookings = []
        // Then add mock data
        self.bookings = createMockBookings()
    }
    
    func addBooking(room: Room, checkInDate: Date, numberOfNights: Int, totalPrice: Double) {
        let newBooking = BookingHistory(
            room: room,
            checkInDate: checkInDate,
            numberOfNights: numberOfNights,
            totalPrice: totalPrice,
            status: .upcoming
        )
        bookings.insert(newBooking, at: 0)
    }
    
    func cancelBooking(_ booking: BookingHistory) {
        if let index = bookings.firstIndex(where: { $0.id == booking.id }) {
            bookings[index].status = .cancelled
        }
    }
    
    private func createMockBookings() -> [BookingHistory] {
        // Create room types
        let singleRoomType = RoomType(
            rTypeID: "SGL", 
            typeName: "Single Room", 
            price: 100, 
            maxGuests: 1, 
            area: 20, 
            services: nil, 
            amenities: nil, 
            figures: nil
        )
        
        let doubleRoomType = RoomType(
            rTypeID: "DBL", 
            typeName: "Double Room", 
            price: 150, 
            maxGuests: 2, 
            area: 30, 
            services: nil, 
            amenities: nil, 
            figures: nil
        )
        
        let vipRoomType = RoomType(
            rTypeID: "VIP", 
            typeName: "VIP Room", 
            price: 250, 
            maxGuests: 2, 
            area: 40, 
            services: nil, 
            amenities: nil, 
            figures: nil
        )
        
        // Create rooms
        let room1 = Room(
            id: "101A", 
            roomStatus: "Available", 
            rTypeID: "SGL", 
            roomType: singleRoomType, 
            bookingDetails: nil
        )
        
        let room2 = Room(
            id: "201B", 
            roomStatus: "Available", 
            rTypeID: "DBL", 
            roomType: doubleRoomType, 
            bookingDetails: nil
        )
        
        let room3 = Room(
            id: "301C", 
            roomStatus: "Available", 
            rTypeID: "VIP", 
            roomType: vipRoomType, 
            bookingDetails: nil
        )
        
        // Create bookings
        return [
            BookingHistory(
                room: room1,
                checkInDate: Date().addingTimeInterval(86400 * 7), // 7 days from now
                numberOfNights: 2,
                totalPrice: 200,
                status: .upcoming
            ),
            BookingHistory(
                room: room2,
                checkInDate: Date().addingTimeInterval(-86400 * 14), // 14 days ago
                numberOfNights: 3,
                totalPrice: 450,
                status: .completed
            ),
            BookingHistory(
                room: room3,
                checkInDate: Date().addingTimeInterval(-86400 * 30), // 30 days ago
                numberOfNights: 1,
                totalPrice: 250,
                status: .cancelled
            )
        ]
    }
}

// Updated BookingHistory model
struct BookingHistory: Identifiable {
    let id = UUID().uuidString
    let room: Room
    let checkInDate: Date
    let numberOfNights: Int
    let totalPrice: Double
    var status: BookingStatus
}

enum BookingStatus: String, CaseIterable {
    case upcoming = "Sắp tới"
    case completed = "Hoàn thành"
    case cancelled = "Đã hủy"
    
    var color: String {
        switch self {
        case .upcoming:
            return "007AFF" // Blue
        case .completed:
            return "34C759" // Green
        case .cancelled:
            return "FF3B30" // Red
        }
    }
}

struct BookingHistoryView: View {
    @StateObject private var viewModel = BookingHistoryViewModel()
    
    var body: some View {
        NavigationView {
            ZStack {
                if viewModel.isLoading {
                    ProgressView()
                } else if let error = viewModel.error {
                    VStack {
                        Text("Lỗi tải dữ liệu")
                            .font(.headline)
                        Text(error.localizedDescription)
                            .font(.subheadline)
                            .foregroundColor(.gray)
                        Button("Thử lại") {
                            Task {
                                await viewModel.fetchBookings()
                            }
                        }
                        .padding()
                        .background(Color.blue)
                        .foregroundColor(.white)
                        .cornerRadius(8)
                    }
                } else if viewModel.bookings.isEmpty {
                    Text("Không có lịch sử đặt phòng")
                        .font(.headline)
                        .foregroundColor(.gray)
                } else {
                    List {
                        ForEach(viewModel.bookings) { booking in
                            NavigationLink(destination: BookingHistoryDetailView(booking: booking)) {
                                BookingHistoryRow(booking: booking, viewModel: viewModel)
                            }
                        }
                    }
                    .listStyle(InsetGroupedListStyle())
                    .refreshable {
                        await viewModel.fetchBookings()
                    }
                }
            }
            .navigationTitle("Lịch sử đặt phòng")
        }
        .task {
            await viewModel.fetchBookings()
        }
    }
}

struct BookingHistoryRow: View {
    let booking: Booking
    let viewModel: BookingHistoryViewModel
    
    private var firstBookingDetail: BookingDetail? {
        booking.bookingDetails?.first
    }
    
    private var roomName: String {
        firstBookingDetail?.room?.roomType?.typeName ?? "Phòng không xác định"
    }
    
    private var roomId: String {
        firstBookingDetail?.roomID ?? "N/A"
    }
    
    var body: some View {
        VStack(alignment: .leading, spacing: 8) {
            HStack {
                Text(roomName)
                    .font(.headline)
                Spacer()
                Text(viewModel.getStatusText(booking.bookingStatus))
                    .font(.subheadline)
                    .padding(.horizontal, 8)
                    .padding(.vertical, 4)
                    .background(viewModel.getStatusColor(booking.bookingStatus).opacity(0.2))
                    .foregroundColor(viewModel.getStatusColor(booking.bookingStatus))
                    .cornerRadius(8)
            }
            
            Text("Mã đặt phòng: \(booking.id)")
                .font(.subheadline)
                .foregroundColor(.gray)
            
            Text("Thời gian: \(viewModel.getFormattedDate(booking.bookingTime))")
                .font(.subheadline)
                .foregroundColor(.gray)
            
            if let detail = firstBookingDetail {
                Text("Check-in: \(viewModel.getFormattedDate(detail.checkinDate))")
                    .font(.subheadline)
                    .foregroundColor(.gray)
                
                Text("Check-out: \(viewModel.getFormattedDate(detail.checkoutDate))")
                    .font(.subheadline)
                    .foregroundColor(.gray)
            }
            
            Text("Tổng tiền: \(String(format: "%.0f", booking.totalAmount))đ")
                .font(.subheadline)
                .bold()
        }
        .padding(.vertical, 4)
    }
}

#Preview {
    BookingHistoryView()
} 
