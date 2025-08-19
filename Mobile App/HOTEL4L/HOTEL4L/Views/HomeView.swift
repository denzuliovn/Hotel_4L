import SwiftUI

struct HomeView: View {
    @Binding var selectedTab: Int
    @StateObject private var roomService = RoomService.shared
    @State private var selectedRoomType: String?
    @State private var showFilter = false
    @State private var searchText = ""
    
    let primaryColor = Color(hex: "b8860b")
    
    var body: some View {
        NavigationView {
            ScrollView {
                VStack(spacing: 24) {
                    // Welcome Section
                    VStack(alignment: .leading, spacing: 8) {
                        Text("Xin chào!")
                            .font(.title)
                            .fontWeight(.bold)
                        
                        Text("Tìm phòng phù hợp với bạn")
                            .font(.subheadline)
                            .foregroundColor(.gray)
                    }
                    .frame(maxWidth: .infinity, alignment: .leading)
                    .padding(.horizontal)
                    
                    // Search Bar
                    HStack {
                        Image(systemName: "magnifyingglass")
                            .foregroundColor(.gray)
                        
                        TextField("Tìm kiếm phòng...", text: $searchText)
                            .textFieldStyle(PlainTextFieldStyle())
                        
                        Button(action: {
                            showFilter = true
                        }) {
                            Image(systemName: "slider.horizontal.3")
                                .foregroundColor(primaryColor)
                        }
                    }
                    .padding()
                    .background(Color.gray.opacity(0.1))
                    .cornerRadius(12)
                    .padding(.horizontal)
                    
                    if roomService.isLoading {
                        ProgressView()
                            .scaleEffect(1.5)
                            .frame(maxWidth: .infinity, maxHeight: .infinity)
                    } else {
                        // Featured Rooms Section
                        if !roomService.rooms.isEmpty {
                            VStack(alignment: .leading, spacing: 16) {
                                Text("Phòng nổi bật")
                                    .font(.title2)
                                    .fontWeight(.bold)
                                    .padding(.horizontal)
                                
                                ScrollView(.horizontal, showsIndicators: false) {
                                    HStack(spacing: 16) {
                                        ForEach(roomService.rooms.prefix(5)) { room in
                                            NavigationLink(destination: RoomDetailView(room: room)) {
                                                featuredRoomCard(room: room)
                                            }
                                        }
                                    }
                                    .padding(.horizontal)
                                }
                            }
                        }
                        
                        // Room Categories Section
                        if !roomService.roomTypes.isEmpty {
                            VStack(alignment: .leading, spacing: 16) {
                                Text("Loại phòng")
                                    .font(.title2)
                                    .fontWeight(.bold)
                                    .padding(.horizontal)
                                
                                LazyVGrid(columns: Array(repeating: GridItem(.flexible(), spacing: 16), count: 2), spacing: 16) {
                                    ForEach(roomService.roomTypes, id: \.rTypeID) { roomType in
                                        categoryCard(type: roomType)
                                    }
                                }
                                .padding(.horizontal)
                            }
                        }
                    }
                }
                .padding(.vertical)
            }
            .refreshable {
                await roomService.fetchRooms()
                await roomService.fetchRoomTypes()
            }
            .overlay {
                if roomService.isLoading {
                    Color.black.opacity(0.1)
                        .ignoresSafeArea()
                        .overlay {
                            ProgressView()
                                .scaleEffect(1.5)
                        }
                }
            }
            .alert("Error", isPresented: .constant(roomService.error != nil)) {
                Button("Retry") {
                    Task {
                        await roomService.fetchRooms()
                        await roomService.fetchRoomTypes()
                    }
                }
            } message: {
                Text(roomService.error?.localizedDescription ?? "Unknown error")
            }
            .navigationTitle("")
            .navigationBarHidden(true)
            .task {
                if roomService.rooms.isEmpty {
                    await roomService.fetchRooms()
                }
                if roomService.roomTypes.isEmpty {
                    await roomService.fetchRoomTypes()
                }
            }
        }
    }
    
    private func featuredRoomCard(room: Room) -> some View {
        VStack(alignment: .leading, spacing: 8) {
            // Room Image
            RoundedRectangle(cornerRadius: 12)
                .fill(Color(hex: "FFE5B4").opacity(0.3))
                .frame(width: 280, height: 200)
                .overlay(
                    VStack {
                        Image(systemName: "photo")
                            .font(.system(size: 40))
                            .foregroundColor(primaryColor)
                        Text("Room Preview")
                            .foregroundColor(primaryColor)
                    }
                )
            
            VStack(alignment: .leading, spacing: 4) {
                Text(room.id)
                    .font(.headline)
                
                if let roomType = room.roomType {
                    Text(roomType.displayName)
                        .font(.subheadline)
                        .foregroundColor(.gray)
                    
                    HStack {
                        Image(systemName: "person.2.fill")
                        Text("\(roomType.maxGuests) người")
                    }
                    .font(.caption)
                    .foregroundColor(.gray)
                    
                    Text("\(Int(roomType.price).formattedWithSeparator)đ")
                        .font(.subheadline)
                        .foregroundColor(primaryColor)
                }
            }
            .padding(.horizontal, 8)
            .padding(.bottom, 8)
        }
        .background(Color.white)
        .cornerRadius(12)
        .shadow(color: Color.black.opacity(0.1), radius: 5)
    }
    
    private func categoryCard(type: RoomType) -> some View {
        Button(action: {
            selectedRoomType = type.rTypeID
            selectedTab = 1
        }) {
            VStack(spacing: 16) {
                Image(systemName: type.icon)
                    .font(.system(size: 32))
                    .foregroundColor(primaryColor)
                
                VStack(spacing: 4) {
                    Text(type.typeName)
                        .font(.headline)
                    
                    Text("\(Int(type.price).formattedWithSeparator)đ")
                        .font(.subheadline)
                        .foregroundColor(primaryColor)
                }
            }
            .frame(maxWidth: .infinity)
            .padding()
            .background(Color.white)
            .cornerRadius(12)
            .shadow(color: Color.black.opacity(0.1), radius: 5)
        }
    }
}

#Preview {
    HomeView(selectedTab: .constant(0))
} 