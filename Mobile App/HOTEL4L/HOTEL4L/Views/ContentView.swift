import SwiftUI

struct ContentView: View {
    let primaryColor = Color(hex: "b8860b")
    @StateObject private var authManager = AuthManager.shared
    @State private var selectedTab = 0
    @State private var showSignIn = false
    
    var body: some View {
        Group {
            if authManager.isAuthenticated {
                if authManager.isManager {
                    ManagerView()
                } else {
                    TabView(selection: $selectedTab) {
                        HomeView(selectedTab: $selectedTab)
                            .tabItem {
                                Label("Trang chủ", systemImage: "house.fill")
                            }
                            .tag(0)
                        
                        SearchView()
                            .tabItem {
                                Label("Tìm kiếm", systemImage: "magnifyingglass")
                            }
                            .tag(1)
                        
                        BookingHistoryView()
                            .tabItem {
                                Label("Lịch sử", systemImage: "clock.fill")
                            }
                            .tag(2)
                        
                        ProfileView()
                            .tabItem {
                                Label("Cá nhân", systemImage: "person.fill")
                            }
                            .tag(3)
                    }
                    .tint(primaryColor)
                }
            } else {
                TabView(selection: $selectedTab) {
                    HomeView(selectedTab: $selectedTab)
                        .tabItem {
                            Label("Trang chủ", systemImage: "house.fill")
                        }
                        .tag(0)
                    
                    SearchView()
                        .tabItem {
                            Label("Tìm kiếm", systemImage: "magnifyingglass")
                        }
                        .tag(1)
                    
                    RequireAuthView(showSignIn: $showSignIn)
                        .tabItem {
                            Label("Lịch sử", systemImage: "clock.fill")
                        }
                        .tag(2)
                    
                    RequireAuthView(showSignIn: $showSignIn)
                        .tabItem {
                            Label("Cá nhân", systemImage: "person.fill")
                        }
                        .tag(3)
                }
                .tint(primaryColor)
                .sheet(isPresented: $showSignIn) {
                    SignInView()
                }
            }
        }
    }
}

struct RequireAuthView: View {
    @Binding var showSignIn: Bool
    let primaryColor = Color(hex: "b8860b")
    
    var body: some View {
        VStack(spacing: 20) {
            Image(systemName: "person.fill.questionmark")
                .font(.system(size: 60))
                .foregroundColor(primaryColor)
            
            Text("Vui lòng đăng nhập")
                .font(.title2)
                .fontWeight(.semibold)
            
            Text("Đăng nhập để xem thông tin của bạn")
                .font(.subheadline)
                .foregroundColor(.gray)
                .multilineTextAlignment(.center)
                .padding(.horizontal)
            
            Button(action: {
                showSignIn = true
            }) {
                Text("Đăng nhập ngay")
                    .font(.headline)
                    .foregroundColor(.white)
                    .frame(maxWidth: .infinity)
                    .padding()
                    .background(primaryColor)
                    .cornerRadius(12)
            }
            .padding(.horizontal)
            .padding(.top)
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity)
        .background(Color.gray.opacity(0.1))
    }
}

#Preview {
    ContentView()
} 