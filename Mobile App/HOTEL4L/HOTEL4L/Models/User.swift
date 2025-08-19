import Foundation

enum UserRole: String, Codable, CaseIterable {
    case customer = "customer"
    case manager = "manager"
    
    var displayName: String {
        switch self {
        case .customer: return "Khách hàng"
        case .manager: return "Quản lý"
        }
    }
}

struct User: Identifiable, Codable {
    let id: String?
    var username: String
    var name: String
    var phone: String
    var dob: String
    var roleName: String
    var email: String
    
    enum CodingKeys: String, CodingKey {
        case id
        case username
        case name
        case phone
        case dob
        case roleName
        case email
    }
    
    init(username: String, name: String = "", phone: String = "", dob: String = "", roleName: String, email: String = "") {
        self.id = nil
        self.username = username
        self.name = name
        self.phone = phone
        self.dob = dob
        self.roleName = roleName
        self.email = email
    }
    
    init(from decoder: Decoder) throws {
        let container = try decoder.container(keyedBy: CodingKeys.self)
        id = try container.decode(String?.self, forKey: .id)
        username = try container.decode(String.self, forKey: .username)
        name = try container.decode(String.self, forKey: .name)
        phone = try container.decode(String.self, forKey: .phone)
        dob = try container.decode(String.self, forKey: .dob)
        roleName = try container.decode(String.self, forKey: .roleName)
        email = try container.decode(String.self, forKey: .email)
    }
    
    func encode(to encoder: Encoder) throws {
        var container = encoder.container(keyedBy: CodingKeys.self)
        try container.encode(id, forKey: .id)
        try container.encode(username, forKey: .username)
        try container.encode(name, forKey: .name)
        try container.encode(phone, forKey: .phone)
        try container.encode(dob, forKey: .dob)
        try container.encode(roleName, forKey: .roleName)
        try container.encode(email, forKey: .email)
    }
} 
