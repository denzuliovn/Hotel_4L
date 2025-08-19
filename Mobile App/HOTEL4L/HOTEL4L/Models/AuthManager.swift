import Foundation

enum AuthError: Error {
    case invalidCredentials
    case networkError
    case serverError
    case userExists
    case invalidInput
    case unknown
    
    var message: String {
        switch self {
        case .invalidCredentials:
            return "Tên đăng nhập hoặc mật khẩu không đúng"
        case .networkError:
            return "Không thể kết nối đến máy chủ"
        case .serverError:
            return "Lỗi máy chủ"
        case .userExists:
            return "Tài khoản đã tồn tại"
        case .invalidInput:
            return "Thông tin không hợp lệ"
        case .unknown:
            return "Đã xảy ra lỗi không xác định"
        }
    }
}

@MainActor
class AuthManager: ObservableObject {
    static let shared = AuthManager()
    private let baseURL = "http://203.210.213.196:3016/api"
    
    @Published var currentUser: User?
    @Published var isAuthenticated = false
    
    // MARK: - Auto Login Configuration
    // TODO: Remove these lines when you don't want auto-login anymore
    private let defaultUsername = "takiya4"
    private let defaultPassword = "123456"
    private var shouldAutoLogin: Bool {
        UserDefaults.standard.bool(forKey: "shouldAutoLogin")
    }
    
    private init() {
        // Enable auto-login by default
        if !UserDefaults.standard.bool(forKey: "autoLoginConfigured") {
            UserDefaults.standard.set(true, forKey: "shouldAutoLogin")
            UserDefaults.standard.set(true, forKey: "autoLoginConfigured")
        }
    }
    
    func checkAuthStatus() {
        if let _ = UserDefaults.standard.string(forKey: "authToken") {
            isAuthenticated = true
        } else if shouldAutoLogin {
            // Auto login if enabled
            Task {
                try? await signIn(username: defaultUsername, password: defaultPassword)
            }
        }
    }
    
    // Add this function to disable auto-login
    func disableAutoLogin() {
        UserDefaults.standard.set(false, forKey: "shouldAutoLogin")
    }
    
    func signIn(username: String, password: String) async throws -> Bool {
        let endpoint = "\(baseURL)/authentications/login"
        
        guard let url = URL(string: endpoint) else {
            throw AuthError.networkError
        }
        
        let body: [String: Any] = [
            "username": username,
            "password": password
        ]
        
        var request = URLRequest(url: url)
        request.httpMethod = "POST"
        request.setValue("application/json", forHTTPHeaderField: "Content-Type")
        request.httpBody = try? JSONSerialization.data(withJSONObject: body)
        
        do {
            let (data, response) = try await URLSession.shared.data(for: request)
            
            guard let httpResponse = response as? HTTPURLResponse else {
                throw AuthError.networkError
            }
            
            print("Response status code: \(httpResponse.statusCode)")
            print("Response data: \(String(data: data, encoding: .utf8) ?? "")")
            
            switch httpResponse.statusCode {
            case 200:
                if let json = try? JSONSerialization.jsonObject(with: data) as? [String: Any],
                   let token = json["token"] as? String,
                   let roleName = json["roleName"] as? String {
                    // Save token and update user state
                    UserDefaults.standard.set(token, forKey: "authToken")
                    currentUser = User(username: username, roleName: roleName)
                    isAuthenticated = true
                    return true
                }
                throw AuthError.serverError
            case 401:
                throw AuthError.invalidCredentials
            case 500:
                throw AuthError.serverError
            default:
                throw AuthError.unknown
            }
        } catch {
            print("Error during sign in: \(error)")
            if error is AuthError {
                throw error
            }
            throw AuthError.networkError
        }
    }
    
    func signUp(username: String, password: String, name: String, phone: String, dob: String, email: String) async throws -> Bool {
        let endpoint = "\(baseURL)/authentications/register"
        
        guard let url = URL(string: endpoint) else {
            throw AuthError.networkError
        }
        
        let body: [String: Any] = [
            "username": username,
            "password": password,
            "roleName": "customer",
            "name": name,
            "dob": dob,
            "phone": phone,
            "email": email
        ]
        
        var request = URLRequest(url: url)
        request.httpMethod = "POST"
        request.setValue("application/json", forHTTPHeaderField: "Content-Type")
        
        let jsonData = try? JSONSerialization.data(withJSONObject: body, options: .prettyPrinted)
        if let jsonString = String(data: jsonData!, encoding: .utf8) {
            print("Request body: \(jsonString)")
        }
        
        request.httpBody = jsonData
        
        do {
            let (data, response) = try await URLSession.shared.data(for: request)
            
            guard let httpResponse = response as? HTTPURLResponse else {
                throw AuthError.networkError
            }
            
            print("Response status code: \(httpResponse.statusCode)")
            print("Response data: \(String(data: data, encoding: .utf8) ?? "")")
            
            switch httpResponse.statusCode {
            case 200, 201:
                return try await signIn(username: username, password: password)
            case 400:
                throw AuthError.invalidInput
            case 409:
                throw AuthError.userExists
            case 500:
                throw AuthError.serverError
            default:
                throw AuthError.unknown
            }
        } catch {
            print("Error during sign up: \(error)")
            if error is AuthError {
                throw error
            }
            throw AuthError.networkError
        }
    }
    
    func signOut() {
        UserDefaults.standard.removeObject(forKey: "authToken")
        currentUser = nil
        isAuthenticated = false
    }
    
    var isManager: Bool {
        currentUser?.roleName == "manager"
    }
} 