import Foundation

struct Room: Identifiable, Codable, Hashable {
    let id: String
    let roomStatus: String
    let rTypeID: String
    var roomType: RoomType?
    var bookingDetails: BookingDetails?
    
    enum CodingKeys: String, CodingKey {
        case id = "roomID"
        case roomStatus = "roomStatus"
        case rTypeID = "rTypeID"
        case roomType = "roomType"
        case bookingDetails = "bookingDetails"
    }
    
    static func == (lhs: Room, rhs: Room) -> Bool {
        return lhs.id == rhs.id
    }
    
    func hash(into hasher: inout Hasher) {
        hasher.combine(id)
    }
}

struct RoomType: Codable, Hashable {
    let rTypeID: String
    let typeName: String
    let price: Double
    let maxGuests: Int
    let area: Int
    let services: [String]?
    let amenities: [String]?
    let figures: [String]?
    
    enum CodingKeys: String, CodingKey {
        case rTypeID
        case typeName
        case price
        case maxGuests
        case area
        case services
        case amenities
        case figures
    }
    
    var displayName: String {
        typeName.replacingOccurrences(of: "_", with: " ")
    }
    
    var icon: String {
        switch rTypeID {
        case "SGL": return "bed.double.fill"
        case "DBL": return "bed.double.fill"
        case "TWN": return "bed.double.fill"
        case "KIN": return "bed.double.fill"
        case "FAM": return "house.fill"
        default: return "bed.double.fill"
        }
    }
    
    static func == (lhs: RoomType, rhs: RoomType) -> Bool {
        return lhs.rTypeID == rhs.rTypeID
    }
    
    func hash(into hasher: inout Hasher) {
        hasher.combine(rTypeID)
    }
}

struct BookingDetails: Codable {
    let checkIn: String
    let checkOut: String
    let customerName: String
    let customerPhone: String
    
    enum CodingKeys: String, CodingKey {
        case checkIn = "check_in"
        case checkOut = "check_out"
        case customerName = "customer_name"
        case customerPhone = "customer_phone"
    }
}

@MainActor
class RoomService: ObservableObject {
    static let shared = RoomService()
    private let baseURL = "http://203.210.213.196:3016"
    
    @Published var rooms: [Room] = []
    @Published var roomTypes: [RoomType] = []
    @Published var isLoading = false
    @Published var error: Error?
    
    private init() {}
    
    func fetchRooms() async {
        isLoading = true
        error = nil
        print("Fetching rooms...")
        
        do {
            guard let url = URL(string: "\(baseURL)/api/rooms") else {
                throw URLError(.badURL)
            }
            
            let (data, response) = try await URLSession.shared.data(from: url)
            
            guard let httpResponse = response as? HTTPURLResponse else {
                throw URLError(.badServerResponse)
            }
            
            print("Room API Response Status: \(httpResponse.statusCode)")
            
            guard httpResponse.statusCode == 200 else {
                throw URLError(.badServerResponse)
            }
            
            // Print raw response for debugging
            if let jsonString = String(data: data, encoding: .utf8) {
                print("Room API Response: \(jsonString)")
            }
            
            let decoder = JSONDecoder()
            do {
                let rooms = try decoder.decode([Room].self, from: data)
                print("Decoded \(rooms.count) rooms")
                self.rooms = rooms
                print("Updated rooms array with \(self.rooms.count) rooms")
            } catch {
                print("Decoding error: \(error)")
                if let decodingError = error as? DecodingError {
                    switch decodingError {
                    case .keyNotFound(let key, let context):
                        print("Key '\(key)' not found: \(context.debugDescription)")
                        print("codingPath: \(context.codingPath)")
                    case .valueNotFound(let value, let context):
                        print("Value '\(value)' not found: \(context.debugDescription)")
                        print("codingPath: \(context.codingPath)")
                    case .typeMismatch(let type, let context):
                        print("Type '\(type)' mismatch: \(context.debugDescription)")
                        print("codingPath: \(context.codingPath)")
                    case .dataCorrupted(let context):
                        print("Data corrupted: \(context.debugDescription)")
                        print("codingPath: \(context.codingPath)")
                    @unknown default:
                        print("Unknown decoding error")
                    }
                }
                throw error
            }
            
            self.isLoading = false
            
        } catch {
            print("Error fetching rooms: \(error.localizedDescription)")
            self.error = error
            self.isLoading = false
        }
    }
    
    func fetchRoomTypes() async {
        isLoading = true
        error = nil
        print("Fetching room types...")
        
        do {
            guard let url = URL(string: "\(baseURL)/api/roomtypes") else {
                throw URLError(.badURL)
            }
            
            let (data, response) = try await URLSession.shared.data(from: url)
            
            guard let httpResponse = response as? HTTPURLResponse else {
                throw URLError(.badServerResponse)
            }
            
            print("Room Types API Response Status: \(httpResponse.statusCode)")
            
            guard httpResponse.statusCode == 200 else {
                throw URLError(.badServerResponse)
            }
            
            // Print raw response for debugging
            if let jsonString = String(data: data, encoding: .utf8) {
                print("Room Types API Response: \(jsonString)")
            }
            
            let decoder = JSONDecoder()
            do {
                let roomTypes = try decoder.decode([RoomType].self, from: data)
                print("Decoded \(roomTypes.count) room types")
                self.roomTypes = roomTypes
            } catch {
                print("Decoding error: \(error)")
                if let decodingError = error as? DecodingError {
                    switch decodingError {
                    case .keyNotFound(let key, let context):
                        print("Key '\(key)' not found: \(context.debugDescription)")
                        print("codingPath: \(context.codingPath)")
                    case .valueNotFound(let value, let context):
                        print("Value '\(value)' not found: \(context.debugDescription)")
                        print("codingPath: \(context.codingPath)")
                    case .typeMismatch(let type, let context):
                        print("Type '\(type)' mismatch: \(context.debugDescription)")
                        print("codingPath: \(context.codingPath)")
                    case .dataCorrupted(let context):
                        print("Data corrupted: \(context.debugDescription)")
                        print("codingPath: \(context.codingPath)")
                    @unknown default:
                        print("Unknown decoding error")
                    }
                }
                throw error
            }
            
            self.isLoading = false
            
        } catch {
            print("Error fetching room types: \(error.localizedDescription)")
            self.error = error
            self.isLoading = false
        }
    }
    
    func getRoomsByType(_ typeID: String) -> [Room] {
        rooms.filter { $0.rTypeID == typeID }
    }
    
    func getRoomType(_ typeID: String) -> RoomType? {
        roomTypes.first { $0.rTypeID == typeID }
    }
    
    // MARK: - Room Management
    
    func addRoom(_ room: Room) async throws {
        isLoading = true
        error = nil
        
        do {
            guard let url = URL(string: "\(baseURL)/api/rooms") else {
                throw URLError(.badURL)
            }
            
            var request = URLRequest(url: url)
            request.httpMethod = "POST"
            request.setValue("application/json", forHTTPHeaderField: "Content-Type")
            
            let encoder = JSONEncoder()
            request.httpBody = try encoder.encode(room)
            
            let (data, response) = try await URLSession.shared.data(for: request)
            
            guard let httpResponse = response as? HTTPURLResponse else {
                throw URLError(.badServerResponse)
            }
            
            print("Add Room API Response Status: \(httpResponse.statusCode)")
            
            guard httpResponse.statusCode == 201 else {
                if let errorMessage = String(data: data, encoding: .utf8) {
                    print("Add Room Error: \(errorMessage)")
                }
                throw URLError(.badServerResponse)
            }
            
            // Refresh rooms list
            await fetchRooms()
            
        } catch {
            print("Error adding room: \(error.localizedDescription)")
            self.error = error
            throw error
        }
        
        isLoading = false
    }
    
    func updateRoom(_ room: Room) async throws {
        isLoading = true
        error = nil
        
        do {
            guard let url = URL(string: "\(baseURL)/api/rooms/\(room.id)") else {
                throw URLError(.badURL)
            }
            
            var request = URLRequest(url: url)
            request.httpMethod = "PUT"
            request.setValue("application/json", forHTTPHeaderField: "Content-Type")
            
            // Create a dictionary with only the required fields
            let roomData: [String: Any] = [
                "roomID": room.id,
                "roomStatus": room.roomStatus,
                "rTypeID": room.rTypeID
            ]
            
            let jsonData = try JSONSerialization.data(withJSONObject: roomData)
            request.httpBody = jsonData
            
            let (_, response) = try await URLSession.shared.data(for: request)
            
            guard let httpResponse = response as? HTTPURLResponse else {
                throw URLError(.badServerResponse)
            }
            
            print("Update Room API Response Status: \(httpResponse.statusCode)")
            
            // Accept both 200 and 204 as successful status codes
            guard httpResponse.statusCode == 200 || httpResponse.statusCode == 204 else {
                throw URLError(.badServerResponse)
            }
            
            print("Successfully updated room with ID: \(room.id)")
            
            // Tạm thời cập nhật local state trước
            if let index = rooms.firstIndex(where: { $0.id == room.id }) {
                rooms[index] = room
            }
            
            // Sau đó fetch lại từ server để đảm bảo đồng bộ
            try await Task.sleep(nanoseconds: 500_000_000) // Đợi 0.5 giây
            await fetchRooms()
            
        } catch {
            print("Error updating room: \(error.localizedDescription)")
            self.error = error
            throw error
        }
        
        isLoading = false
    }
    
    func deleteRoom(_ roomID: String) async throws {
        isLoading = true
        error = nil
        
        do {
            let urlString = "\(baseURL)/api/rooms/\(roomID)"
            print("Delete Room URL: \(urlString)")
            
            guard let url = URL(string: urlString) else {
                throw URLError(.badURL)
            }
            
            var request = URLRequest(url: url)
            request.httpMethod = "DELETE"
            
            print("Sending DELETE request to: \(urlString)")
            let (_, response) = try await URLSession.shared.data(for: request)
            
            guard let httpResponse = response as? HTTPURLResponse else {
                throw URLError(.badServerResponse)
            }
            
            print("Delete Room API Response Status: \(httpResponse.statusCode)")
            print("Delete Room API Response Headers: \(httpResponse.allHeaderFields)")
            
            // Accept both 200 and 204 as successful status codes
            guard httpResponse.statusCode == 200 || httpResponse.statusCode == 204 else {
                throw URLError(.badServerResponse)
            }
            
            print("Successfully deleted room with ID: \(roomID)")
            // Refresh rooms list
            await fetchRooms()
            
        } catch {
            print("Error deleting room: \(error.localizedDescription)")
            if let urlError = error as? URLError {
                print("URL Error Code: \(urlError.code.rawValue)")
                print("URL Error Description: \(urlError.localizedDescription)")
            }
            self.error = error
            throw error
        }
        
        isLoading = false
    }
    
    // MARK: - Room Type Management
    
    func addRoomType(_ roomType: RoomType) async throws {
        isLoading = true
        error = nil
        
        do {
            guard let url = URL(string: "\(baseURL)/api/roomtypes") else {
                throw URLError(.badURL)
            }
            
            var request = URLRequest(url: url)
            request.httpMethod = "POST"
            request.setValue("application/json", forHTTPHeaderField: "Content-Type")
            
            let encoder = JSONEncoder()
            request.httpBody = try encoder.encode(roomType)
            
            let (data, response) = try await URLSession.shared.data(for: request)
            
            guard let httpResponse = response as? HTTPURLResponse else {
                throw URLError(.badServerResponse)
            }
            
            print("Add Room Type API Response Status: \(httpResponse.statusCode)")
            
            guard httpResponse.statusCode == 201 else {
                if let errorMessage = String(data: data, encoding: .utf8) {
                    print("Add Room Type Error: \(errorMessage)")
                }
                throw URLError(.badServerResponse)
            }
            
            // Refresh room types list
            await fetchRoomTypes()
            
        } catch {
            print("Error adding room type: \(error.localizedDescription)")
            self.error = error
            throw error
        }
        
        isLoading = false
    }
    
    func updateRoomType(_ roomType: RoomType) async throws {
        isLoading = true
        error = nil
        
        do {
            guard let url = URL(string: "\(baseURL)/api/roomtypes/\(roomType.rTypeID)") else {
                throw URLError(.badURL)
            }
            
            var request = URLRequest(url: url)
            request.httpMethod = "PUT"
            request.setValue("application/json", forHTTPHeaderField: "Content-Type")
            
            // Create a dictionary with only the required fields
            let roomTypeData: [String: Any] = [
                "rTypeID": roomType.rTypeID,
                "typeName": roomType.typeName,
                "price": roomType.price,
                "maxGuests": roomType.maxGuests,
                "area": roomType.area,
                "services": roomType.services ?? [],
                "amenities": roomType.amenities ?? [],
                "figures": roomType.figures ?? []
            ]
            
            let jsonData = try JSONSerialization.data(withJSONObject: roomTypeData)
            request.httpBody = jsonData
            
            let (data, response) = try await URLSession.shared.data(for: request)
            
            guard let httpResponse = response as? HTTPURLResponse else {
                throw URLError(.badServerResponse)
            }
            
            print("Update Room Type API Response Status: \(httpResponse.statusCode)")
            
            if let errorMessage = String(data: data, encoding: .utf8) {
                print("Update Room Type Response: \(errorMessage)")
            }
            
            guard httpResponse.statusCode == 200 else {
                throw URLError(.badServerResponse)
            }
            
            // Refresh room types list
            await fetchRoomTypes()
            
        } catch {
            print("Error updating room type: \(error.localizedDescription)")
            self.error = error
            throw error
        }
        
        isLoading = false
    }
    
    func deleteRoomType(_ typeID: String) async throws {
        isLoading = true
        error = nil
        
        do {
            guard let url = URL(string: "\(baseURL)/api/roomtypes/\(typeID)") else {
                throw URLError(.badURL)
            }
            
            var request = URLRequest(url: url)
            request.httpMethod = "DELETE"
            request.setValue("application/json", forHTTPHeaderField: "Content-Type")
            
            let (data, response) = try await URLSession.shared.data(for: request)
            
            guard let httpResponse = response as? HTTPURLResponse else {
                throw URLError(.badServerResponse)
            }
            
            print("Delete Room Type API Response Status: \(httpResponse.statusCode)")
            
            if let errorMessage = String(data: data, encoding: .utf8) {
                print("Delete Room Type Response: \(errorMessage)")
            }
            
            guard httpResponse.statusCode == 200 else {
                throw URLError(.badServerResponse)
            }
            
            // Refresh room types list
            await fetchRoomTypes()
            
        } catch {
            print("Error deleting room type: \(error.localizedDescription)")
            self.error = error
            throw error
        }
        
        isLoading = false
    }
} 
