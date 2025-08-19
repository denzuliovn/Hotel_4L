import SwiftUI

struct ManagerView: View {
    let primaryColor = Color(hex: "b8860b")
    @StateObject private var authManager = AuthManager.shared
    @State private var shouldNavigateToRoomManagement = false
    @State private var showRoomManagement = false
    
    var body: some View {
        NavigationView {
            VStack(spacing: 20) {
                // Manager Header
                VStack(spacing: 16) {
                    Image(systemName: "person.circle.fill")
                        .font(.system(size: 60))
                        .foregroundColor(primaryColor)
                    
                    Text("Quản lý")
                        .font(.title2)
                        .fontWeight(.bold)
                    
                    Text("Chào mừng, \(authManager.currentUser?.name ?? "")")
                        .font(.subheadline)
                        .foregroundColor(.gray)
                }
                .padding(.top, 40)
                
                // Manager Functions
                VStack(spacing: 16) {
                    NavigationLink(destination: RoomManagementView(shouldNavigateBack: $shouldNavigateToRoomManagement), isActive: $showRoomManagement) {
                        managerFunctionButton(
                            icon: "bed.double.fill",
                            title: "Quản lý phòng",
                            color: .blue
                        )
                    }
                    
                    managerFunctionButton(
                        icon: "calendar",
                        title: "Quản lý đặt phòng",
                        color: .green
                    )
                    
                    managerFunctionButton(
                        icon: "person.2.fill",
                        title: "Quản lý người dùng",
                        color: .orange
                    )
                    
                    managerFunctionButton(
                        icon: "chart.bar.fill",
                        title: "Thống kê",
                        color: .purple
                    )
                }
                .padding()
                
                Spacer()
                
                // Logout Button
                Button(action: {
                    authManager.signOut()
                }) {
                    HStack {
                        Image(systemName: "rectangle.portrait.and.arrow.right")
                        Text("Đăng xuất")
                    }
                    .foregroundColor(.red)
                    .frame(maxWidth: .infinity)
                    .padding()
                    .background(Color.red.opacity(0.1))
                    .cornerRadius(12)
                }
                .padding(.horizontal)
                .padding(.bottom, 20)
            }
            .navigationBarTitleDisplayMode(.inline)
            .onChange(of: shouldNavigateToRoomManagement) { shouldNavigate in
                if shouldNavigate {
                    // Delay 0.5 giây trước khi quay lại màn hình quản lý phòng
                    DispatchQueue.main.asyncAfter(deadline: .now() + 0.5) {
                        showRoomManagement = true
                        shouldNavigateToRoomManagement = false
                    }
                }
            }
        }
    }
    
    private func managerFunctionButton(icon: String, title: String, color: Color) -> some View {
        HStack {
            Image(systemName: icon)
                .font(.title2)
                .foregroundColor(color)
                .frame(width: 40)
            
            Text(title)
                .font(.headline)
                .foregroundColor(.black)
            
            Spacer()
            
            Image(systemName: "chevron.right")
                .foregroundColor(.gray)
        }
        .padding()
        .background(Color.white)
        .cornerRadius(12)
        .shadow(color: Color.black.opacity(0.05), radius: 5)
    }
}

#Preview {
    ManagerView()
} 