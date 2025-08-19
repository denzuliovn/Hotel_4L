import SwiftUI

struct RoomManagementView: View {
    @StateObject private var roomService = RoomService.shared
    @Environment(\.dismiss) private var dismiss
    @Binding var shouldNavigateBack: Bool
    @State private var selectedTab = 0
    @State private var showAddRoom = false
    @State private var showAddRoomType = false
    @State private var showEditRoom = false
    @State private var selectedRoom: Room?
    @State private var selectedRoomType: RoomType?
    @State private var showDeleteAlert = false
    @State private var itemToDelete: Any?
    @State private var showErrorAlert = false
    @State private var errorMessage = ""
    
    let primaryColor = Color(hex: "b8860b")
    
    var body: some View {
        VStack(spacing: 0) {
            // Tab Selection
            Picker("", selection: $selectedTab) {
                Text("Phòng").tag(0)
                Text("Loại phòng").tag(1)
            }
            .pickerStyle(SegmentedPickerStyle())
            .padding()
            
            if selectedTab == 0 {
                // Rooms List
                List {
                    ForEach(roomService.rooms) { room in
                        RoomManagementRow(room: room)
                            .contentShape(Rectangle())
                            .onTapGesture {
                                selectedRoom = room
                                showEditRoom = true
                            }
                            .swipeActions(edge: .trailing, allowsFullSwipe: false) {
                                Button(role: .destructive) {
                                    itemToDelete = room
                                    showDeleteAlert = true
                                } label: {
                                    Label("Xóa", systemImage: "trash")
                                }
                            }
                    }
                }
                .listStyle(PlainListStyle())
            } else {
                // Room Types List
                List {
                    ForEach(roomService.roomTypes, id: \.rTypeID) { roomType in
                        RoomTypeManagementRow(roomType: roomType)
                            .contentShape(Rectangle())
                            .onTapGesture {
                                selectedRoomType = roomType
                                showAddRoomType = true
                            }
                            .swipeActions(edge: .trailing, allowsFullSwipe: false) {
                                Button(role: .destructive) {
                                    itemToDelete = roomType
                                    showDeleteAlert = true
                                } label: {
                                    Label("Xóa", systemImage: "trash")
                                }
                            }
                    }
                }
                .listStyle(PlainListStyle())
            }
        }
        .navigationTitle(selectedTab == 0 ? "Quản lý phòng" : "Quản lý loại phòng")
        .navigationBarItems(
            leading: Button("Quay lại") {
                dismiss()
            },
            trailing: Button(action: {
                if selectedTab == 0 {
                    showAddRoom = true
                } else {
                    selectedRoomType = nil
                    showAddRoomType = true
                }
            }) {
                Image(systemName: "plus")
                    .foregroundColor(primaryColor)
            }
        )
        .sheet(isPresented: $showAddRoom) {
            // Refresh after add room sheet is dismissed
            Task {
                await roomService.fetchRooms()
                dismiss()
            }
        } content: {
            AddEditRoomView(mode: .add, shouldNavigateBack: $shouldNavigateBack)
        }
        .sheet(isPresented: $showAddRoomType) {
            // Refresh after add/edit room type sheet is dismissed
            Task {
                await roomService.fetchRoomTypes()
                await roomService.fetchRooms()
                dismiss()
            }
        } content: {
            AddEditRoomTypeView(mode: .add, roomType: selectedRoomType, shouldNavigateBack: $shouldNavigateBack)
        }
        .sheet(item: $selectedRoom) { room in
            AddEditRoomView(mode: .edit, room: room, shouldNavigateBack: $shouldNavigateBack)
        }
        .task {
            await roomService.fetchRooms()
            await roomService.fetchRoomTypes()
        }
        .refreshable {
            await roomService.fetchRooms()
            await roomService.fetchRoomTypes()
        }
        .onChange(of: selectedTab) { _ in
            // Refresh when switching tabs
            Task {
                await roomService.fetchRooms()
                await roomService.fetchRoomTypes()
            }
        }
        .alert("Xác nhận xóa", isPresented: $showDeleteAlert) {
            Button("Hủy", role: .cancel) {
                itemToDelete = nil
            }
            Button("Xóa", role: .destructive) {
                Task {
                    if let room = itemToDelete as? Room {
                        do {
                            try await roomService.deleteRoom(room.id)
                            // Sau khi xóa thành công, cập nhật lại danh sách
                            await roomService.fetchRooms()
                            dismiss()
                        } catch {
                            errorMessage = "Không thể xóa phòng. Vui lòng thử lại."
                            showErrorAlert = true
                        }
                    } else if let roomType = itemToDelete as? RoomType {
                        do {
                            try await roomService.deleteRoomType(roomType.rTypeID)
                            // Sau khi xóa thành công, cập nhật lại danh sách
                            await roomService.fetchRoomTypes()
                            // Cập nhật cả danh sách phòng vì có thể có phòng thuộc loại này
                            await roomService.fetchRooms()
                            dismiss()
                        } catch {
                            errorMessage = "Không thể xóa loại phòng. Vui lòng thử lại."
                            showErrorAlert = true
                        }
                    }
                    itemToDelete = nil
                }
            }
        } message: {
            if let room = itemToDelete as? Room {
                Text("Bạn có chắc chắn muốn xóa phòng \(room.id)?")
            } else if let roomType = itemToDelete as? RoomType {
                Text("Bạn có chắc chắn muốn xóa loại phòng \(roomType.displayName)?")
            } else {
                Text("")
            }
        }
        .alert("Lỗi", isPresented: $showErrorAlert) {
            Button("Đóng", role: .cancel) {}
        } message: {
            Text(errorMessage)
        }
    }
}

struct RoomManagementRow: View {
    let room: Room
    let primaryColor = Color(hex: "b8860b")
    
    var body: some View {
        HStack(spacing: 16) {
            // Room Icon
            Circle()
                .fill(primaryColor.opacity(0.1))
                .frame(width: 50, height: 50)
                .overlay(
                    Image(systemName: "bed.double.fill")
                        .foregroundColor(primaryColor)
                )
            
            // Room Details
            VStack(alignment: .leading, spacing: 4) {
                Text("Phòng \(room.id)")
                    .font(.headline)
                
                if let roomType = room.roomType {
                    Text(roomType.displayName)
                        .font(.subheadline)
                        .foregroundColor(.gray)
                }
            }
            
            Spacer()
            
            // Status Indicator
            Circle()
                .fill(room.roomStatus == "Available" ? Color.green : Color.red)
                .frame(width: 12, height: 12)
        }
        .padding(.vertical, 8)
    }
}

struct RoomTypeManagementRow: View {
    let roomType: RoomType
    let primaryColor = Color(hex: "b8860b")
    
    var body: some View {
        HStack(spacing: 16) {
            // Room Type Icon
            Circle()
                .fill(primaryColor.opacity(0.1))
                .frame(width: 50, height: 50)
                .overlay(
                    Image(systemName: roomType.icon)
                        .foregroundColor(primaryColor)
                )
            
            // Room Type Details
            VStack(alignment: .leading, spacing: 4) {
                Text(roomType.displayName)
                    .font(.headline)
                
                HStack {
                    Image(systemName: "person.2.fill")
                    Text("\(roomType.maxGuests) người")
                    Text("•")
                    Text("\(roomType.area)m²")
                }
                .font(.caption)
                .foregroundColor(.gray)
            }
            
            Spacer()
            
            // Price
            Text("\(Int(roomType.price).formattedWithSeparator)đ")
                .font(.subheadline)
                .foregroundColor(primaryColor)
        }
        .padding(.vertical, 8)
    }
}

enum EditMode {
    case add
    case edit
}

struct AddEditRoomView: View {
    let mode: EditMode
    var room: Room?
    @Environment(\.dismiss) private var dismiss
    @StateObject private var roomService = RoomService.shared
    @Binding var shouldNavigateBack: Bool
    
    @State private var roomID = ""
    @State private var selectedRoomType: RoomType?
    @State private var roomStatus = "Available"
    @State private var isLoading = false
    @State private var error: Error?
    
    let primaryColor = Color(hex: "b8860b")
    
    var body: some View {
        NavigationView {
            Form {
                Section(header: Text("Thông tin phòng")) {
                    TextField("Mã phòng", text: $roomID)
                    
                    Picker("Loại phòng", selection: $selectedRoomType) {
                        Text("Chọn loại phòng").tag(Optional<RoomType>.none)
                        ForEach(roomService.roomTypes, id: \.rTypeID) { type in
                            Text(type.displayName).tag(Optional(type))
                        }
                    }
                    
                    Picker("Trạng thái", selection: $roomStatus) {
                        Text("Trống").tag("Available")
                        Text("Đã đặt").tag("Booked")
                        Text("Bảo trì").tag("Maintaining")
                    }
                }
            }
            .navigationTitle(mode == .add ? "Thêm phòng" : "Sửa phòng")
            .navigationBarItems(
                leading: Button("Hủy") {
                    dismiss()
                },
                trailing: Button(mode == .add ? "Thêm" : "Lưu") {
                    Task {
                        await saveRoom()
                    }
                }
                .disabled(roomID.isEmpty || selectedRoomType == nil)
            )
            .onAppear {
                if let room = room {
                    roomID = room.id
                    selectedRoomType = room.roomType
                    roomStatus = room.roomStatus
                }
                
                Task {
                    await roomService.fetchRoomTypes()
                }
            }
            .overlay {
                if isLoading {
                    ProgressView()
                        .scaleEffect(1.5)
                        .frame(maxWidth: .infinity, maxHeight: .infinity)
                        .background(Color.black.opacity(0.2))
                }
            }
            .alert("Lỗi", isPresented: .constant(error != nil)) {
                Button("OK") {
                    error = nil
                }
            } message: {
                Text(error?.localizedDescription ?? "")
            }
        }
    }
    
    private func saveRoom() async {
        guard let roomType = selectedRoomType else { return }
        
        isLoading = true
        error = nil
        
        do {
            let room = Room(
                id: roomID,
                roomStatus: roomStatus,
                rTypeID: roomType.rTypeID,
                roomType: roomType,
                bookingDetails: nil
            )
            
            if mode == .add {
                try await roomService.addRoom(room)
            } else {
                try await roomService.updateRoom(room)
            }
            
            // Đánh dấu để quay về và vào lại màn hình quản lý
            shouldNavigateBack = true
            dismiss()
        } catch {
            self.error = error
        }
        
        isLoading = false
    }
}

struct AddEditRoomTypeView: View {
    let mode: EditMode
    var roomType: RoomType?
    @Environment(\.dismiss) private var dismiss
    @StateObject private var roomService = RoomService.shared
    @Binding var shouldNavigateBack: Bool
    
    @State private var typeID = ""
    @State private var typeName = ""
    @State private var price: Double = 0
    @State private var maxGuests = 2
    @State private var area = 20
    @State private var services: [String] = []
    @State private var amenities: [String] = []
    @State private var figures: [String] = []
    @State private var isLoading = false
    @State private var error: Error?
    
    let primaryColor = Color(hex: "b8860b")
    
    var body: some View {
        NavigationView {
            Form {
                Section(header: Text("Thông tin loại phòng")) {
                    if mode == .add {
                        TextField("Mã loại phòng", text: $typeID)
                    } else {
                        Text("Mã loại phòng: \(typeID)")
                    }
                    TextField("Tên loại phòng", text: $typeName)
                    
                    HStack {
                        Text("Giá")
                        Spacer()
                        TextField("Giá", value: $price, format: .number)
                            .keyboardType(.numberPad)
                            .multilineTextAlignment(.trailing)
                    }
                    
                    Stepper("Số người tối đa: \(maxGuests)", value: $maxGuests, in: 1...10)
                    Stepper("Diện tích: \(area)m²", value: $area, in: 10...100)
                }
            }
            .navigationTitle(mode == .add ? "Thêm loại phòng" : "Sửa loại phòng")
            .navigationBarItems(
                leading: Button("Hủy") {
                    dismiss()
                },
                trailing: Button(mode == .add ? "Thêm" : "Lưu") {
                    Task {
                        await saveRoomType()
                    }
                }
                .disabled(typeID.isEmpty || typeName.isEmpty || price <= 0)
            )
            .onAppear {
                if let roomType = roomType {
                    typeID = roomType.rTypeID
                    typeName = roomType.typeName
                    price = roomType.price
                    maxGuests = roomType.maxGuests
                    area = roomType.area
                    services = roomType.services ?? []
                    amenities = roomType.amenities ?? []
                    figures = roomType.figures ?? []
                }
            }
            .overlay {
                if isLoading {
                    ProgressView()
                        .scaleEffect(1.5)
                        .frame(maxWidth: .infinity, maxHeight: .infinity)
                        .background(Color.black.opacity(0.2))
                }
            }
            .alert("Lỗi", isPresented: .constant(error != nil)) {
                Button("OK") {
                    error = nil
                }
            } message: {
                Text(error?.localizedDescription ?? "")
            }
        }
    }
    
    private func saveRoomType() async {
        isLoading = true
        error = nil
        
        do {
            let roomType = RoomType(
                rTypeID: typeID,
                typeName: typeName,
                price: price,
                maxGuests: maxGuests,
                area: area,
                services: services,
                amenities: amenities,
                figures: figures
            )
            
            if mode == .add {
                try await roomService.addRoomType(roomType)
            } else {
                try await roomService.updateRoomType(roomType)
            }
            
            // Đánh dấu để quay về và vào lại màn hình quản lý
            shouldNavigateBack = true
            dismiss()
        } catch {
            self.error = error
        }
        
        isLoading = false
    }
} 
