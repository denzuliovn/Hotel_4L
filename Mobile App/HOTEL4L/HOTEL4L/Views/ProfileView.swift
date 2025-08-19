import SwiftUI

struct UserProfile {
    var avatar: String?
    var fullName: String
    var email: String
    var phoneNumber: String
    var address: String
}

class ProfileManager: ObservableObject {
    static let shared = ProfileManager()
    
    @Published var userProfile = UserProfile(
        avatar: nil,
        fullName: "Nguyễn Văn A",
        email: "nguyenvana@gmail.com",
        phoneNumber: "0123456789",
        address: "123 Đường ABC, Quận XYZ, TP.HCM"
    )
}

struct ProfileView: View {
    @StateObject private var authManager = AuthManager.shared
    @State private var isEditing = false
    @State private var editedName = ""
    @State private var editedPhone = ""
    
    // Colors
    let primaryColor = Color(hex: "b8860b")
    let secondaryColor = Color(hex: "f5f5f5")
    let accentColor = Color(hex: "5c3614")
    
    var body: some View {
        NavigationView {
            ScrollView {
                VStack(spacing: 25) {
                    // Profile Header
                    VStack(spacing: 15) {
                        Image(systemName: "person.circle.fill")
                            .font(.system(size: 80))
                            .foregroundColor(primaryColor)
                            .padding(.top, 20)
                        
                        Text(authManager.currentUser?.name ?? "")
                            .font(.title2)
                            .fontWeight(.bold)
                        
                        Text(authManager.currentUser?.username ?? "")
                            .font(.subheadline)
                            .foregroundColor(.gray)
                    }
                    .frame(maxWidth: .infinity)
                    .padding(.vertical)
                    .background(Color.white)
                    .cornerRadius(15)
                    .shadow(color: Color.black.opacity(0.05), radius: 5)
                    
                    // User Information
                    VStack(spacing: 0) {
                        if isEditing {
                            // Edit Mode
                            VStack(spacing: 20) {
                                editField(title: "Họ và tên", text: $editedName)
                                editField(title: "Số điện thoại", text: $editedPhone)
                            }
                            .padding()
                        } else {
                            // View Mode
                            infoRow(icon: "person.fill", title: "Họ và tên", value: authManager.currentUser?.name ?? "")
                            Divider().padding(.horizontal)
                            infoRow(icon: "phone.fill", title: "Số điện thoại", value: authManager.currentUser?.phone ?? "")
                        }
                    }
                    .background(Color.white)
                    .cornerRadius(15)
                    .shadow(color: Color.black.opacity(0.05), radius: 5)
                    
                    // Action Buttons
                    VStack(spacing: 15) {
                        // Edit/Save Button
                        Button(action: {
                            if isEditing {
                                saveChanges()
                            }
                            isEditing.toggle()
                        }) {
                            HStack {
                                Image(systemName: isEditing ? "checkmark" : "square.and.pencil")
                                Text(isEditing ? "Lưu thay đổi" : "Chỉnh sửa thông tin")
                            }
                            .frame(maxWidth: .infinity)
                            .padding()
                            .background(primaryColor)
                            .foregroundColor(.white)
                            .cornerRadius(12)
                        }
                        
                        // Cancel Button (when editing)
                        if isEditing {
                            Button(action: {
                                cancelEdit()
                            }) {
                                Text("Hủy")
                                    .frame(maxWidth: .infinity)
                                    .padding()
                                    .background(Color.gray.opacity(0.1))
                                    .foregroundColor(.gray)
                                    .cornerRadius(12)
                            }
                        }
                        
                        // Logout Button
                        Button(action: {
                            authManager.signOut()
                        }) {
                            HStack {
                                Image(systemName: "rectangle.portrait.and.arrow.right")
                                Text("Đăng xuất")
                            }
                            .frame(maxWidth: .infinity)
                            .padding()
                            .background(Color.red.opacity(0.1))
                            .foregroundColor(.red)
                            .cornerRadius(12)
                        }
                    }
                }
                .padding()
            }
            .background(secondaryColor.ignoresSafeArea())
            .navigationBarTitleDisplayMode(.inline)
            .navigationTitle("Thông tin cá nhân")
            .onAppear {
                initializeEditFields()
            }
        }
    }
    
    private func initializeEditFields() {
        editedName = authManager.currentUser?.name ?? ""
        editedPhone = authManager.currentUser?.phone ?? ""
    }
    
    private func saveChanges() {
        // TODO: Implement API call to update user information
        // For now, just update the local state
        if var user = authManager.currentUser {
            user.name = editedName
            user.phone = editedPhone
            authManager.currentUser = user
        }
    }
    
    private func cancelEdit() {
        isEditing = false
        initializeEditFields()
    }
    
    private func infoRow(icon: String, title: String, value: String) -> some View {
        HStack(spacing: 15) {
            Image(systemName: icon)
                .foregroundColor(primaryColor)
                .frame(width: 30)
            
            VStack(alignment: .leading, spacing: 4) {
                Text(title)
                    .font(.subheadline)
                    .foregroundColor(.gray)
                
                Text(value)
                    .font(.body)
            }
            
            Spacer()
        }
        .padding()
    }
    
    private func editField(title: String, text: Binding<String>) -> some View {
        VStack(alignment: .leading, spacing: 8) {
            Text(title)
                .font(.subheadline)
                .foregroundColor(.gray)
            
            TextField("", text: text)
                .textFieldStyle(RoundedBorderTextFieldStyle())
        }
    }
}

struct EditProfileView: View {
    @Environment(\.presentationMode) var presentationMode
    @StateObject private var authManager = AuthManager.shared
    let primaryColor = Color(hex: "b8860b")
    
    @State private var editedFullName: String = ""
    @State private var editedPhone: String = ""
    
    var body: some View {
        NavigationView {
            Form {
                Section(header: Text("Thông tin cá nhân")) {
                    TextField("Họ và tên", text: $editedFullName)
                    TextField("Số điện thoại", text: $editedPhone)
                }
            }
            .navigationTitle("Chỉnh sửa hồ sơ")
            .navigationBarItems(
                leading: Button("Hủy") {
                    presentationMode.wrappedValue.dismiss()
                },
                trailing: Button("Lưu") {
                    saveChanges()
                }
                .foregroundColor(primaryColor)
            )
            .onAppear {
                editedFullName = authManager.currentUser?.name ?? ""
                editedPhone = authManager.currentUser?.phone ?? ""
            }
        }
    }
    
    private func saveChanges() {
        if var user = authManager.currentUser {
            user.name = editedFullName
            user.phone = editedPhone
            authManager.currentUser = user
        }
        presentationMode.wrappedValue.dismiss()
    }
}

#Preview {
    ProfileView()
} 
