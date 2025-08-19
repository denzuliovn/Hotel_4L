import SwiftUI

struct SignUpView: View {
    @Environment(\.dismiss) private var dismiss
    @StateObject private var authManager = AuthManager.shared
    @State private var username = ""
    @State private var password = ""
    @State private var confirmPassword = ""
    @State private var name = ""
    @State private var phone = ""
    @State private var email = ""
    @State private var dob = Date()
    @State private var showPassword = false
    @State private var showConfirmPassword = false
    @State private var isLoading = false
    @State private var errorMessage: String?
    @State private var showSignIn = false
    
    // Colors
    let primaryColor = Color(hex: "b8860b") // Golden color
    let secondaryColor = Color(hex: "f5f5f5") // Light gray background
    let accentColor = Color(hex: "5c3614") // Dark brown accent
    
    private let dateFormatter: DateFormatter = {
        let formatter = DateFormatter()
        formatter.dateFormat = "yyyy-MM-dd"
        return formatter
    }()
    
    var body: some View {
        NavigationView {
            ZStack {
                // Background gradient
                LinearGradient(
                    gradient: Gradient(colors: [secondaryColor, .white]),
                    startPoint: .top,
                    endPoint: .bottom
                )
                .ignoresSafeArea()
                
                VStack(spacing: 0) {
                    ScrollView(showsIndicators: false) {
                        VStack(spacing: 25) {
                            // Logo Section with animation
                            VStack(spacing: 10) {
                                Image(systemName: "building.columns.fill")
                                    .font(.system(size: 60))
                                    .foregroundColor(primaryColor)
                                    .shadow(color: Color.black.opacity(0.1), radius: 5, x: 0, y: 3)
                                
                                Text("HOTEL4L")
                                    .font(.system(size: 32, weight: .bold, design: .serif))
                                    .foregroundColor(accentColor)
                                
                                Text("Tạo tài khoản mới")
                                    .font(.system(size: 16, weight: .medium))
                                    .foregroundColor(accentColor.opacity(0.8))
                            }
                            .padding(.top, 20)
                            
                            // Form Section with improved styling
                            VStack(spacing: 20) {
                                // Username Field
                                createField(
                                    title: "Tên đăng nhập",
                                    placeholder: "Nhập tên đăng nhập",
                                    text: $username,
                                    icon: "person.fill",
                                    autocapitalization: false
                                )
                                
                                // Full Name Field
                                createField(
                                    title: "Họ và tên",
                                    placeholder: "Nhập họ và tên",
                                    text: $name,
                                    icon: "person.text.rectangle.fill"
                                )
                                
                                // Phone Number Field
                                createField(
                                    title: "Số điện thoại",
                                    placeholder: "Nhập số điện thoại",
                                    text: $phone,
                                    icon: "phone.fill",
                                    keyboardType: .phonePad
                                )
                                
                                // Email Field
                                createField(
                                    title: "Email",
                                    placeholder: "Nhập địa chỉ email",
                                    text: $email,
                                    icon: "envelope.fill",
                                    keyboardType: .emailAddress,
                                    contentType: .emailAddress,
                                    autocapitalization: false
                                )
                                
                                // Date of Birth Field
                                VStack(alignment: .leading, spacing: 8) {
                                    Text("Ngày sinh")
                                        .font(.system(size: 16, weight: .medium))
                                        .foregroundColor(accentColor)
                                    
                                    HStack {
                                        Image(systemName: "calendar")
                                            .foregroundColor(primaryColor)
                                            .font(.system(size: 18))
                                            .frame(width: 30)
                                        
                                        DatePicker("", selection: $dob, in: ...Date(), displayedComponents: .date)
                                            .labelsHidden()
                                    }
                                    .padding(12)
                                    .background(Color.white)
                                    .cornerRadius(10)
                                    .overlay(
                                        RoundedRectangle(cornerRadius: 10)
                                            .stroke(Color.gray.opacity(0.3), lineWidth: 1)
                                    )
                                }
                                
                                // Password Field
                                createPasswordField(
                                    title: "Mật khẩu", 
                                    placeholder: "Nhập mật khẩu",
                                    text: $password,
                                    showPassword: $showPassword
                                )
                                
                                // Confirm Password Field
                                createPasswordField(
                                    title: "Xác nhận mật khẩu", 
                                    placeholder: "Nhập lại mật khẩu",
                                    text: $confirmPassword,
                                    showPassword: $showConfirmPassword
                                )
                                
                                // Error message
                                if let error = errorMessage {
                                    Text(error)
                                        .font(.footnote)
                                        .foregroundColor(.red)
                                        .padding(.horizontal)
                                        .padding(.top, 5)
                                        .multilineTextAlignment(.center)
                                }
                            }
                            .padding(.horizontal, 25)
                        }
                        .padding(.bottom, 30)
                    }
                    
                    // Fixed Bottom Buttons
                    VStack(spacing: 16) {
                        // Terms and conditions
                        Text("Bằng cách đăng ký, bạn đồng ý với các điều khoản sử dụng và chính sách bảo mật của chúng tôi.")
                            .font(.system(size: 12))
                            .foregroundColor(.gray)
                            .multilineTextAlignment(.center)
                            .padding(.horizontal, 10)
                        
                        // Signup Button with animation
                        Button(action: signUp) {
                            HStack {
                                Spacer()
                                
                                if isLoading {
                                    ProgressView()
                                        .progressViewStyle(CircularProgressViewStyle(tint: .white))
                                        .scaleEffect(1.2)
                                } else {
                                    Text("ĐĂNG KÝ")
                                        .font(.system(size: 16, weight: .bold))
                                }
                                
                                Spacer()
                            }
                            .frame(height: 56)
                            .foregroundColor(.white)
                            .background(
                                LinearGradient(
                                    gradient: Gradient(colors: [primaryColor, accentColor]),
                                    startPoint: .leading,
                                    endPoint: .trailing
                                )
                            )
                            .cornerRadius(15)
                            .shadow(color: primaryColor.opacity(0.3), radius: 5, x: 0, y: 3)
                        }
                        .disabled(isLoading)
                        
                        // Divider
                        HStack {
                            Rectangle()
                                .fill(Color.gray.opacity(0.3))
                                .frame(height: 1)
                            
                            Text("hoặc")
                                .font(.system(size: 14))
                                .foregroundColor(.gray)
                                .padding(.horizontal, 10)
                            
                            Rectangle()
                                .fill(Color.gray.opacity(0.3))
                                .frame(height: 1)
                        }
                        
                        // Sign In button
                        Button(action: {
                            showSignIn = true
                        }) {
                            HStack {
                                Spacer()
                                
                                Text("ĐĂNG NHẬP")
                                    .font(.system(size: 16, weight: .semibold))
                                
                                Spacer()
                            }
                            .frame(height: 56)
                            .foregroundColor(primaryColor)
                            .background(Color.white)
                            .cornerRadius(15)
                            .overlay(
                                RoundedRectangle(cornerRadius: 15)
                                    .stroke(primaryColor, lineWidth: 1.5)
                            )
                        }
                    }
                    .padding(.horizontal, 25)
                    .padding(.vertical, 20)
                    .background(Color.white)
                    .shadow(color: Color.black.opacity(0.05), radius: 10, x: 0, y: -5)
                }
            }
            .navigationBarTitleDisplayMode(.inline)
            .navigationBarItems(leading: Button(action: {
                dismiss()
            }) {
                Image(systemName: "xmark")
                    .font(.system(size: 16, weight: .bold))
                    .foregroundColor(accentColor)
                    .padding(8)
                    .background(Color.white.opacity(0.8))
                    .clipShape(Circle())
            })
            .sheet(isPresented: $showSignIn) {
                SignInView()
            }
        }
    }
    
    // Helper function for creating text fields
    private func createField(
        title: String,
        placeholder: String,
        text: Binding<String>,
        icon: String,
        keyboardType: UIKeyboardType = .default,
        contentType: UITextContentType? = nil,
        autocapitalization: Bool = true
    ) -> some View {
        VStack(alignment: .leading, spacing: 8) {
            Text(title)
                .font(.system(size: 16, weight: .medium))
                .foregroundColor(accentColor)
            
            HStack {
                Image(systemName: icon)
                    .foregroundColor(primaryColor)
                    .font(.system(size: 18))
                    .frame(width: 30)
                
                TextField(placeholder, text: text)
                    .keyboardType(keyboardType)
                    .autocapitalization(autocapitalization ? .words : .none)
                    .if(contentType != nil) { view in
                        view.textContentType(contentType!)
                    }
            }
            .padding(12)
            .background(Color.white)
            .cornerRadius(10)
            .overlay(
                RoundedRectangle(cornerRadius: 10)
                    .stroke(Color.gray.opacity(0.3), lineWidth: 1)
            )
            .shadow(color: Color.black.opacity(0.05), radius: 3, x: 0, y: 2)
        }
    }
    
    // Helper function for creating password fields
    private func createPasswordField(
        title: String,
        placeholder: String,
        text: Binding<String>,
        showPassword: Binding<Bool>
    ) -> some View {
        VStack(alignment: .leading, spacing: 8) {
            Text(title)
                .font(.system(size: 16, weight: .medium))
                .foregroundColor(accentColor)
            
            HStack {
                Image(systemName: "lock.fill")
                    .foregroundColor(primaryColor)
                    .font(.system(size: 18))
                    .frame(width: 30)
                
                if showPassword.wrappedValue {
                    TextField(placeholder, text: text)
                        .textContentType(.newPassword)
                } else {
                    SecureField(placeholder, text: text)
                        .textContentType(.newPassword)
                }
                
                Button(action: {
                    showPassword.wrappedValue.toggle()
                }) {
                    Image(systemName: showPassword.wrappedValue ? "eye.slash.fill" : "eye.fill")
                        .foregroundColor(primaryColor.opacity(0.7))
                        .frame(width: 30)
                }
            }
            .padding(12)
            .background(Color.white)
            .cornerRadius(10)
            .overlay(
                RoundedRectangle(cornerRadius: 10)
                    .stroke(Color.gray.opacity(0.3), lineWidth: 1)
            )
            .shadow(color: Color.black.opacity(0.05), radius: 3, x: 0, y: 2)
        }
    }
    
    private func signUp() {
        // Validate inputs
        guard !username.isEmpty else {
            errorMessage = "Vui lòng nhập tên đăng nhập"
            return
        }
        
        guard !name.isEmpty else {
            errorMessage = "Vui lòng nhập họ và tên"
            return
        }
        
        guard !phone.isEmpty else {
            errorMessage = "Vui lòng nhập số điện thoại"
            return
        }
        
        guard !email.isEmpty else {
            errorMessage = "Vui lòng nhập email"
            return
        }
        
        // Basic email validation
        let emailRegex = "[A-Z0-9a-z._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,64}"
        let emailPredicate = NSPredicate(format:"SELF MATCHES %@", emailRegex)
        guard emailPredicate.evaluate(with: email) else {
            errorMessage = "Email không hợp lệ"
            return
        }
        
        guard !password.isEmpty else {
            errorMessage = "Vui lòng nhập mật khẩu"
            return
        }
        
        guard password == confirmPassword else {
            errorMessage = "Mật khẩu xác nhận không khớp"
            return
        }
        
        isLoading = true
        errorMessage = nil
        
        Task {
            do {
                let success = try await authManager.signUp(
                    username: username,
                    password: password,
                    name: name,
                    phone: phone,
                    dob: dateFormatter.string(from: dob),
                    email: email
                )
                if success {
                    dismiss()
                }
            } catch let error as AuthError {
                errorMessage = error.message
            } catch {
                errorMessage = "Đã xảy ra lỗi. Vui lòng thử lại"
            }
            isLoading = false
        }
    }
}

// Helper extension for conditional modifiers
extension View {
    @ViewBuilder func `if`<Content: View>(_ condition: Bool, transform: (Self) -> Content) -> some View {
        if condition {
            transform(self)
        } else {
            self
        }
    }
}

#Preview {
    SignUpView()
} 