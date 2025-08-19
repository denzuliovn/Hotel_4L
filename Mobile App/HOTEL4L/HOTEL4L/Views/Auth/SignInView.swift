import SwiftUI

struct SignInView: View {
    @Environment(\.dismiss) private var dismiss
    @StateObject private var authManager = AuthManager.shared
    @State private var username = ""
    @State private var password = ""
    @State private var showPassword = false
    @State private var isLoading = false
    @State private var errorMessage: String?
    @State private var showSignUp = false
    @State private var showForgotPassword = false
    
    // Colors
    let primaryColor = Color(hex: "b8860b") // Golden color
    let secondaryColor = Color(hex: "f5f5f5") // Light gray background
    let accentColor = Color(hex: "5c3614") // Dark brown accent
    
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
                        VStack(spacing: 30) {
                            // Logo Section with animation
                            VStack(spacing: 15) {
                                Image(systemName: "building.columns.fill")
                                    .font(.system(size: 70))
                                    .foregroundColor(primaryColor)
                                    .shadow(color: Color.black.opacity(0.1), radius: 5, x: 0, y: 3)
                                    .padding(.bottom, 10)
                                
                                Text("HOTEL4L")
                                    .font(.system(size: 36, weight: .bold, design: .serif))
                                    .foregroundColor(accentColor)
                                
                                Text("Luxury Awaits")
                                    .font(.system(size: 18, weight: .light, design: .serif))
                                    .foregroundColor(accentColor.opacity(0.8))
                                    .italic()
                            }
                            .padding(.top, 40)
                            
                            // Form Section with improved styling
                            VStack(spacing: 25) {
                                // Username Field
                                VStack(alignment: .leading, spacing: 8) {
                                    Text("Tên đăng nhập")
                                        .font(.system(size: 16, weight: .medium))
                                        .foregroundColor(accentColor)
                                    
                                    HStack {
                                        Image(systemName: "person.fill")
                                            .foregroundColor(primaryColor)
                                            .font(.system(size: 18))
                                            .frame(width: 30)
                                        
                                        TextField("Nhập tên đăng nhập", text: $username)
                                            .autocapitalization(.none)
                                            .textContentType(.username)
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
                                
                                // Password Field
                                VStack(alignment: .leading, spacing: 8) {
                                    Text("Mật khẩu")
                                        .font(.system(size: 16, weight: .medium))
                                        .foregroundColor(accentColor)
                                    
                                    HStack {
                                        Image(systemName: "lock.fill")
                                            .foregroundColor(primaryColor)
                                            .font(.system(size: 18))
                                            .frame(width: 30)
                                        
                                        if showPassword {
                                            TextField("Nhập mật khẩu", text: $password)
                                                .textContentType(.password)
                                        } else {
                                            SecureField("Nhập mật khẩu", text: $password)
                                                .textContentType(.password)
                                        }
                                        
                                        Button(action: {
                                            showPassword.toggle()
                                        }) {
                                            Image(systemName: showPassword ? "eye.slash.fill" : "eye.fill")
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
                                
                                // Forgot Password Link
                                HStack {
                                    Spacer()
                                    
                                    Button(action: {
                                        showForgotPassword = true
                                    }) {
                                        Text("Quên mật khẩu?")
                                            .font(.system(size: 14))
                                            .foregroundColor(primaryColor)
                                            .underline()
                                    }
                                }
                                .padding(.top, -10)
                                
                                // Error message
                                if let error = errorMessage {
                                    Text(error)
                                        .font(.footnote)
                                        .foregroundColor(.red)
                                        .padding(.horizontal)
                                        .padding(.top, -5)
                                }
                            }
                            .padding(.horizontal, 25)
                            .padding(.top, 20)
                        }
                        .padding(.bottom, 30)
                    }
                    
                    // Fixed Bottom Buttons
                    VStack(spacing: 16) {
                        // Sign In Button with animation
                        Button(action: signIn) {
                            HStack {
                                Spacer()
                                
                                if isLoading {
                                    ProgressView()
                                        .progressViewStyle(CircularProgressViewStyle(tint: .white))
                                        .scaleEffect(1.2)
                                } else {
                                    Text("ĐĂNG NHẬP")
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
                        
                        // Register button
                        Button(action: {
                            showSignUp = true
                        }) {
                            HStack {
                                Spacer()
                                
                                Text("TẠO TÀI KHOẢN MỚI")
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
            .sheet(isPresented: $showSignUp) {
                SignUpView()
            }
            .sheet(isPresented: $showForgotPassword) {
                ForgotPasswordView()
            }
        }
    }
    
    private func signIn() {
        guard !username.isEmpty else {
            errorMessage = "Vui lòng nhập tên đăng nhập"
            return
        }
        
        guard !password.isEmpty else {
            errorMessage = "Vui lòng nhập mật khẩu"
            return
        }
        
        isLoading = true
        errorMessage = nil
        
        Task {
            do {
                let success = try await authManager.signIn(username: username, password: password)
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

struct ForgotPasswordView: View {
    @Environment(\.dismiss) private var dismiss
    @State private var email = ""
    @State private var isLoading = false
    @State private var message: String?
    @State private var isSuccess = false
    
    let primaryColor = Color(hex: "b8860b")
    let accentColor = Color(hex: "5c3614")
    
    var body: some View {
        NavigationView {
            ZStack {
                Color(hex: "f9f9f9").ignoresSafeArea()
                
                VStack(spacing: 30) {
                    // Header
                    VStack(spacing: 15) {
                        Image(systemName: "key.fill")
                            .font(.system(size: 50))
                            .foregroundColor(primaryColor)
                        
                        Text("Khôi phục mật khẩu")
                            .font(.system(size: 24, weight: .bold))
                            .foregroundColor(accentColor)
                        
                        Text("Vui lòng nhập email của bạn. Chúng tôi sẽ gửi cho bạn hướng dẫn đặt lại mật khẩu.")
                            .font(.system(size: 16))
                            .multilineTextAlignment(.center)
                            .foregroundColor(.gray)
                            .padding(.horizontal)
                    }
                    .padding(.top, 30)
                    
                    // Form
                    VStack(alignment: .leading, spacing: 10) {
                        Text("Email")
                            .font(.system(size: 16, weight: .medium))
                            .foregroundColor(accentColor)
                        
                        HStack {
                            Image(systemName: "envelope.fill")
                                .foregroundColor(primaryColor)
                                .font(.system(size: 18))
                                .frame(width: 30)
                            
                            TextField("Nhập email của bạn", text: $email)
                                .keyboardType(.emailAddress)
                                .autocapitalization(.none)
                                .textContentType(.emailAddress)
                        }
                        .padding(12)
                        .background(Color.white)
                        .cornerRadius(10)
                        .overlay(
                            RoundedRectangle(cornerRadius: 10)
                                .stroke(Color.gray.opacity(0.3), lineWidth: 1)
                        )
                    }
                    .padding(.horizontal, 25)
                    
                    // Message
                    if let message = message {
                        Text(message)
                            .font(.system(size: 14))
                            .foregroundColor(isSuccess ? .green : .red)
                            .multilineTextAlignment(.center)
                            .padding(.horizontal, 25)
                    }
                    
                    // Submit Button
                    Button(action: resetPassword) {
                        HStack {
                            Spacer()
                            
                            if isLoading {
                                ProgressView()
                                    .progressViewStyle(CircularProgressViewStyle(tint: .white))
                            } else {
                                Text("GỬI YÊU CẦU")
                                    .font(.system(size: 16, weight: .bold))
                            }
                            
                            Spacer()
                        }
                        .frame(height: 56)
                        .foregroundColor(.white)
                        .background(primaryColor)
                        .cornerRadius(15)
                    }
                    .padding(.horizontal, 25)
                    .padding(.top, 10)
                    .disabled(isLoading || email.isEmpty)
                    
                    Spacer()
                }
            }
            .navigationBarItems(leading: Button(action: {
                dismiss()
            }) {
                Image(systemName: "arrow.left")
                    .foregroundColor(accentColor)
            })
        }
    }
    
    private func resetPassword() {
        guard !email.isEmpty else { return }
        
        isLoading = true
        
        // Simulate API call
        DispatchQueue.main.asyncAfter(deadline: .now() + 1.5) {
            isSuccess = true
            message = "Hướng dẫn đặt lại mật khẩu đã được gửi đến email \(email)"
            isLoading = false
        }
    }
}

#Preview {
    SignInView()
} 