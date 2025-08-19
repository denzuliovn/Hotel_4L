import SwiftUI

struct SearchView: View {
    @StateObject private var roomService = RoomService.shared
    @State private var selectedRoomType: String?
    @State private var showFilter = false
    
    let primaryColor = Color(hex: "b8860b")
    
    var filteredRooms: [Room] {
        if let type = selectedRoomType {
            return roomService.rooms.filter { $0.rTypeID == type }
        }
        return roomService.rooms
    }
    
    var body: some View {
        NavigationView {
            VStack(spacing: 0) {
                // Filter Section
                VStack(spacing: 16) {
                    // Filter Pills
                    ScrollView(.horizontal, showsIndicators: false) {
                        HStack(spacing: 12) {
                            filterPill(title: "Tất cả", type: nil)
                            ForEach(roomService.roomTypes, id: \.rTypeID) { type in
                                filterPill(title: type.displayName, type: type.rTypeID)
                            }
                        }
                        .padding(.horizontal)
                    }
                }
                .padding(.vertical)
                .background(Color.white)
                .shadow(color: Color.black.opacity(0.05), radius: 5)
                
                if roomService.isLoading {
                    ProgressView()
                        .scaleEffect(1.5)
                        .frame(maxWidth: .infinity, maxHeight: .infinity)
                } else if filteredRooms.isEmpty {
                    emptyStateView
                } else {
                    // Rooms List
                    ScrollView {
                        LazyVStack(spacing: 16) {
                            ForEach(filteredRooms) { room in
                                NavigationLink(destination: RoomDetailView(room: room)) {
                                    RoomCard(room: room)
                                }
                            }
                        }
                        .padding()
                    }
                }
            }
            .navigationTitle("Tìm kiếm")
            .navigationBarItems(trailing: Button(action: {
                showFilter = true
            }) {
                Image(systemName: "slider.horizontal.3")
                    .foregroundColor(primaryColor)
            })
            .sheet(isPresented: $showFilter) {
                FilterView()
            }
            .task {
                if roomService.rooms.isEmpty {
                    print("Fetching initial data in SearchView")
                    await roomService.fetchRooms()
                    await roomService.fetchRoomTypes()
                }
            }
            .refreshable {
                print("Refreshing data in SearchView")
                await roomService.fetchRooms()
                await roomService.fetchRoomTypes()
            }
        }
    }
    
    private var emptyStateView: some View {
        VStack(spacing: 16) {
            Image(systemName: "magnifyingglass")
                .font(.system(size: 60))
                .foregroundColor(primaryColor)
            
            Text("Không tìm thấy phòng phù hợp")
                .font(.headline)
            
            Text("Hãy thử điều chỉnh bộ lọc của bạn")
                .font(.subheadline)
                .foregroundColor(.gray)
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity)
        .background(Color.gray.opacity(0.1))
    }
    
    private func filterPill(title: String, type: String?) -> some View {
        Button(action: {
            withAnimation {
                selectedRoomType = selectedRoomType == type ? nil : type
            }
        }) {
            Text(title)
                .font(.subheadline)
                .padding(.horizontal, 16)
                .padding(.vertical, 8)
                .background(selectedRoomType == type ? primaryColor : Color.gray.opacity(0.1))
                .foregroundColor(selectedRoomType == type ? .white : .black)
                .cornerRadius(20)
        }
    }
}

struct RoomCard: View {
    let room: Room
    let primaryColor = Color(hex: "b8860b")
    
    var body: some View {
        HStack(spacing: 16) {
            // Room Image
            RoundedRectangle(cornerRadius: 8)
                .fill(Color(hex: "FFE5B4").opacity(0.3))
                .frame(width: 100, height: 100)
                .overlay(
                    VStack {
                        Image(systemName: "photo")
                            .font(.system(size: 32))
                            .foregroundColor(primaryColor)
                        Text("Preview")
                            .font(.caption)
                            .foregroundColor(primaryColor)
                    }
                )
            
            // Room Details
            VStack(alignment: .leading, spacing: 4) {
                if let roomType = room.roomType {
                    Text(roomType.displayName)
                        .font(.headline)
                    
                    Text("Phòng \(room.id)")
                        .font(.subheadline)
                        .foregroundColor(.gray)
                    
                    HStack {
                        Image(systemName: "person.fill")
                        Text("\(roomType.maxGuests) người")
                        Spacer()
                        Image(systemName: "ruler")
                        Text("\(roomType.area)m²")
                    }
                    .font(.subheadline)
                    .foregroundColor(.gray)
                    
                    Text("\(Int(roomType.price).formattedWithSeparator)đ/đêm")
                        .font(.headline)
                        .foregroundColor(primaryColor)
                } else {
                    Text(room.id)
                        .font(.headline)
                    Text("Loading...")
                        .font(.subheadline)
                        .foregroundColor(.gray)
                }
            }
            
            Spacer()
            
            // Status Indicator
            VStack {
                Circle()
                    .fill(room.roomStatus == "Available" ? Color.green : Color.red)
                    .frame(width: 8, height: 8)
                
                Image(systemName: "chevron.right")
                    .foregroundColor(.gray)
            }
        }
        .padding()
        .background(Color.white)
        .cornerRadius(12)
        .shadow(color: Color.black.opacity(0.05), radius: 5)
    }
}

#Preview {
    SearchView()
} 
