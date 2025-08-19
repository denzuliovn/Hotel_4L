import Foundation

struct Booking: Codable, Identifiable {
    let bookingID: String
    let bookingTime: Date
    let totalAmount: Double
    let bookingStatus: String
    let paymentStatus: Bool
    let paymentID: String?
    let customerID: String
    let employeeID: String
    let customer: Customer?
    let employee: Employee?
    var bookingDetails: [BookingDetail]?
    
    var id: String { bookingID }
}

struct BookingRequest: Codable {
    let customerID: String
    let employeeID: String?  // Có thể null
    let bookingTime: Date
    let totalAmount: Double
    let bookingStatus: String
    let paymentStatus: Bool
    let bookingDetails: [BookingDetailRequest]
    
    init(customerID: String, 
         roomID: String,
         checkIn: Date,
         checkOut: Date,
         pricePerDay: Double) {
        self.customerID = customerID
        self.employeeID = "emp000001"  // Default employee ID
        self.bookingTime = Date()
        self.bookingStatus = "Confirmed"
        self.paymentStatus = false
        
        // Tính số ngày và tổng tiền
        let days = Calendar.current.dateComponents([.day], from: checkIn, to: checkOut).day ?? 1
        let totalPrice = Double(days) * pricePerDay
        self.totalAmount = totalPrice
        
        // Tạo booking detail
        self.bookingDetails = [
            BookingDetailRequest(
                checkinDate: checkIn,
                checkoutDate: checkOut,
                detailStatus: "Confirmed",
                pricePerDay: pricePerDay,
                totalPrice: totalPrice,
                roomID: roomID
            )
        ]
    }
}

struct BookingDetailRequest: Codable {
    let checkinDate: Date
    let checkoutDate: Date
    let detailStatus: String
    let pricePerDay: Double
    let totalPrice: Double
    let roomID: String
}

struct Customer: Codable {
    let customerID: String
    let cName: String
    let gender: String
    let email: String
    let dob: Date
    let phone: String
    let address: String
    let idCard: String
    let point: Int
    let bookings: [Booking]?
}

struct CustomerRequest: Codable {
    let cName: String
    let gender: String
    let email: String
    let dob: Date
    let phone: String
    let address: String
    let idCard: String
}

struct BookingDetail: Codable, Identifiable {
    let detailID: String
    let checkinDate: Date
    let checkoutDate: Date
    let detailStatus: String
    let pricePerDay: Double
    let totalPrice: Double
    let bookingID: String
    let roomID: String
    var room: Room?
    
    var id: String { detailID }
}

struct Employee: Codable {
    let employeeID: String
    let eName: String
    let dob: Date
    let hireDate: Date
    let salary: Double
    let email: String
    let phone: String
    let managerID: String
    let shifts: [Shift]?
}

struct Shift: Codable {
    let shiftDate: Date
    let shiftOrder: Int
    let employeeID: String
} 