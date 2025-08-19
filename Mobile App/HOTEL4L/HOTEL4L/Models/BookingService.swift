import Foundation

class BookingService {
    static let shared = BookingService()
    private let baseURL = "http://203.210.213.196:3016/api"
    
    private lazy var decoder: JSONDecoder = {
        let decoder = JSONDecoder()
        decoder.dateDecodingStrategy = .custom { decoder in
            let container = try decoder.singleValueContainer()
            let dateString = try container.decode(String.self)
            
            let formatters = [
                "yyyy-MM-dd'T'HH:mm:ss.SSS",
                "yyyy-MM-dd'T'HH:mm:ss"
            ].map { format -> DateFormatter in
                let formatter = DateFormatter()
                formatter.dateFormat = format
                return formatter
            }
            
            for formatter in formatters {
                if let date = formatter.date(from: dateString) {
                    return date
                }
            }
            
            throw DecodingError.dataCorruptedError(
                in: container,
                debugDescription: "Không thể chuyển đổi chuỗi ngày tháng: \(dateString)"
            )
        }
        return decoder
    }()
    
    private lazy var encoder: JSONEncoder = {
        let encoder = JSONEncoder()
        encoder.dateEncodingStrategy = .iso8601
        return encoder
    }()
    
    private init() {}
    
    // MARK: - Booking Methods
    
    func createBooking(request: BookingRequest) async throws -> Booking {
        guard let url = URL(string: "\(baseURL)/bookings") else {
            throw URLError(.badURL)
        }
        
        var urlRequest = URLRequest(url: url)
        urlRequest.httpMethod = "POST"
        urlRequest.setValue("application/json", forHTTPHeaderField: "Content-Type")
        urlRequest.httpBody = try encoder.encode(request)
        
        let (data, response) = try await URLSession.shared.data(for: urlRequest)
        
        guard let httpResponse = response as? HTTPURLResponse,
              httpResponse.statusCode == 201 else {
            if let errorMessage = String(data: data, encoding: .utf8) {
                print("Error response: \(errorMessage)")
            }
            throw URLError(.badServerResponse)
        }
        
        return try decoder.decode(Booking.self, from: data)
    }
    
    func updateCustomer(_ customer: CustomerRequest, customerID: String) async throws {
        guard let url = URL(string: "\(baseURL)/customers/\(customerID)") else {
            throw URLError(.badURL)
        }
        
        var urlRequest = URLRequest(url: url)
        urlRequest.httpMethod = "PUT"
        urlRequest.setValue("application/json", forHTTPHeaderField: "Content-Type")
        urlRequest.httpBody = try encoder.encode(customer)
        
        let (_, response) = try await URLSession.shared.data(for: urlRequest)
        
        guard let httpResponse = response as? HTTPURLResponse,
              httpResponse.statusCode == 200 else {
            throw URLError(.badServerResponse)
        }
    }
    
    // MARK: - Existing Methods
    
    func fetchBookings() async throws -> [Booking] {
        // 1. Lấy danh sách phòng và loại phòng trước
        let rooms = try await fetchAllRooms()
        let roomTypes = try await fetchAllRoomTypes()
        
        // 2. Tạo dictionary để tra cứu nhanh
        var roomDict: [String: Room] = [:]
        var roomTypeDict: [String: RoomType] = [:]
        
        for var room in rooms {
            if let roomType = roomTypes.first(where: { $0.rTypeID == room.rTypeID }) {
                room.roomType = roomType
            }
            roomDict[room.id] = room
        }
        
        // 3. Lấy bookings từ customer
        guard let url = URL(string: "\(baseURL)/customers/takiya4") else {
            throw URLError(.badURL)
        }
        
        let (data, response) = try await URLSession.shared.data(from: url)
        
        guard let httpResponse = response as? HTTPURLResponse,
              httpResponse.statusCode == 200 else {
            throw URLError(.badServerResponse)
        }
        
        let customer = try decoder.decode(Customer.self, from: data)
        var bookings = customer.bookings ?? []
        
        // 4. Lấy booking details và cập nhật thông tin phòng
        for i in 0..<bookings.count {
            if let details = try? await fetchBookingDetails(bookingID: bookings[i].id) {
                var updatedDetails = details
                
                for j in 0..<updatedDetails.count {
                    if let room = roomDict[updatedDetails[j].roomID] {
                        updatedDetails[j].room = room
                    }
                }
                
                bookings[i].bookingDetails = updatedDetails
            }
        }
        
        return bookings
    }
    
    func fetchBookingDetails(bookingID: String) async throws -> [BookingDetail] {
        guard let url = URL(string: "\(baseURL)/bookingDetails/\(bookingID)") else {
            throw URLError(.badURL)
        }
        
        let (data, response) = try await URLSession.shared.data(from: url)
        
        guard let httpResponse = response as? HTTPURLResponse,
              httpResponse.statusCode == 200 else {
            throw URLError(.badServerResponse)
        }
        
        return try decoder.decode([BookingDetail].self, from: data)
    }
    
    func fetchAllRooms() async throws -> [Room] {
        guard let url = URL(string: "\(baseURL)/rooms") else {
            throw URLError(.badURL)
        }
        
        let (data, response) = try await URLSession.shared.data(from: url)
        
        guard let httpResponse = response as? HTTPURLResponse,
              httpResponse.statusCode == 200 else {
            throw URLError(.badServerResponse)
        }
        
        return try decoder.decode([Room].self, from: data)
    }
    
    func fetchAllRoomTypes() async throws -> [RoomType] {
        guard let url = URL(string: "\(baseURL)/roomtypes") else {
            throw URLError(.badURL)
        }
        
        let (data, response) = try await URLSession.shared.data(from: url)
        
        guard let httpResponse = response as? HTTPURLResponse,
              httpResponse.statusCode == 200 else {
            throw URLError(.badServerResponse)
        }
        
        return try decoder.decode([RoomType].self, from: data)
    }
    
    func cancelBooking(bookingID: String) async throws {
        guard let url = URL(string: "\(baseURL)/bookings/\(bookingID)/cancel") else {
            throw URLError(.badURL)
        }
        
        var request = URLRequest(url: url)
        request.httpMethod = "PUT"
        
        let (_, response) = try await URLSession.shared.data(for: request)
        
        guard let httpResponse = response as? HTTPURLResponse,
              httpResponse.statusCode == 200 else {
            throw URLError(.badServerResponse)
        }
    }
} 
