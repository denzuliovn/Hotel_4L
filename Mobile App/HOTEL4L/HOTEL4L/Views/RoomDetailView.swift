import SwiftUI

struct RoomDetailView: View {
    let room: Room
    let primaryColor = Color(hex: "b8860b")
    
    @State private var selectedImageIndex = 0
    @State private var showBookingSheet = false
    @State private var numberOfNights = 1
    @State private var checkInDate = Date()
    
    // Mock room images
    private let mockImages = [
        (name: "hotel_room_1", color: Color(hex: "FFE5B4")),
        (name: "hotel_room_2", color: Color(hex: "FFD700")),
        (name: "hotel_room_3", color: Color(hex: "DAA520")),
        (name: "hotel_room_4", color: Color(hex: "B8860B"))
    ]
    
    var body: some View {
        ZStack(alignment: .bottom) {
            ScrollView {
                VStack(alignment: .leading, spacing: 0) {
                    // Image Carousel
                    TabView(selection: $selectedImageIndex) {
                        ForEach(0..<mockImages.count, id: \.self) { index in
                            RoundedRectangle(cornerRadius: 0)
                                .fill(mockImages[index].color.opacity(0.3))
                                .overlay(
                                    VStack {
                                        Image(systemName: "photo")
                                            .font(.system(size: 40))
                                            .foregroundColor(mockImages[index].color)
                                        Text(mockImages[index].name)
                                            .foregroundColor(mockImages[index].color)
                                    }
                                )
                        }
                    }
                    .tabViewStyle(PageTabViewStyle(indexDisplayMode: .automatic))
                    .frame(height: 300)
                    
                    VStack(alignment: .leading, spacing: 20) {
                        // Room Header
                        VStack(alignment: .leading, spacing: 8) {
                            HStack {
                                Text(room.id)
                                    .font(.title)
                                    .fontWeight(.bold)
                                
                                Spacer()
                                
                                if let roomType = room.roomType {
                                    Text(roomType.displayName)
                                        .font(.subheadline)
                                        .padding(.horizontal, 12)
                                        .padding(.vertical, 6)
                                        .background(primaryColor.opacity(0.1))
                                        .foregroundColor(primaryColor)
                                        .cornerRadius(8)
                                }
                            }
                            
                            if let roomType = room.roomType {
                                HStack {
                                    Label("\(roomType.area)m²", systemImage: "square.fill")
                                    Spacer()
                                    Label("\(roomType.maxGuests) người", systemImage: "person.fill")
                                    Spacer()
                                    HStack {
                                        Image(systemName: "star.fill")
                                            .foregroundColor(.yellow)
                                        Text("4.8")
                                    }
                                }
                                .font(.subheadline)
                                .foregroundColor(.gray)
                            }
                        }
                        
                        Divider()
                        
                        // Description
                        VStack(alignment: .leading, spacing: 12) {
                            Text("Mô tả")
                                .font(.headline)
                            
                            Text("Phòng được thiết kế hiện đại, đầy đủ tiện nghi, view đẹp, phù hợp cho cả gia đình.")
                                .font(.subheadline)
                                .foregroundColor(.gray)
                        }
                        .padding()
                        .background(Color.white)
                        .cornerRadius(12)
                        
                        // Amenities
                        VStack(alignment: .leading, spacing: 12) {
                            Text("Tiện nghi")
                                .font(.headline)
                            
                            LazyVGrid(columns: [
                                GridItem(.flexible()),
                                GridItem(.flexible())
                            ], spacing: 16) {
                                ForEach(defaultAmenities, id: \.self) { amenity in
                                    HStack {
                                        Image(systemName: amenityIcon(for: amenity))
                                            .foregroundColor(primaryColor)
                                        Text(amenity)
                                            .font(.subheadline)
                                    }
                                }
                            }
                        }
                        .padding()
                        .background(Color.white)
                        .cornerRadius(12)
                        
                        // Policies
                        VStack(alignment: .leading, spacing: 12) {
                            Text("Chính sách")
                                .font(.headline)
                            
                            VStack(spacing: 8) {
                                policyRow(icon: "clock", title: "Nhận phòng", detail: "14:00")
                                policyRow(icon: "clock", title: "Trả phòng", detail: "12:00")
                                if let roomType = room.roomType {
                                    policyRow(icon: "creditcard", title: "Đặt cọc", detail: "\(Int(roomType.price * 0.3).formattedWithSeparator)đ")
                                }
                            }
                        }
                        .padding()
                        .background(Color.white)
                        .cornerRadius(12)
                    }
                    .padding()
                }
            }
            
            // Booking Bar
            VStack(spacing: 0) {
                Divider()
                
                HStack {
                    if let roomType = room.roomType {
                        VStack(alignment: .leading) {
                            Text("\(Int(roomType.price).formattedWithSeparator)đ")
                                .font(.title2)
                                .fontWeight(.bold)
                                .foregroundColor(primaryColor)
                            
                            Text("mỗi đêm")
                                .font(.caption)
                                .foregroundColor(.gray)
                        }
                    }
                    
                    Spacer()
                    
                    Button(action: {
                        showBookingSheet = true
                    }) {
                        Text("Đặt phòng")
                            .font(.headline)
                            .foregroundColor(.white)
                            .frame(height: 50)
                            .frame(minWidth: 140)
                            .background(primaryColor)
                            .cornerRadius(12)
                    }
                }
                .padding()
                .background(.white)
            }
        }
        .ignoresSafeArea(edges: .top)
        .sheet(isPresented: $showBookingSheet) {
            BookingDateSelectionView(room: room, checkInDate: $checkInDate, numberOfNights: $numberOfNights)
                .presentationDetents([.large])
        }
    }
    
    // Default amenities since API doesn't provide them
    private var defaultAmenities: [String] {
        ["WiFi", "Điều hòa", "TV", "Tủ lạnh", "Máy nước nóng", "Đồ vệ sinh cá nhân"]
    }
    
    private func policyRow(icon: String, title: String, detail: String) -> some View {
        HStack {
            Image(systemName: icon)
                .foregroundColor(primaryColor)
            Text(title)
                .foregroundColor(.gray)
            Spacer()
            Text(detail)
                .foregroundColor(.black)
        }
        .font(.subheadline)
    }
    
    private func amenityIcon(for amenity: String) -> String {
        switch amenity {
        case "WiFi": return "wifi"
        case "Điều hòa": return "snowflake"
        case "TV": return "tv"
        case "Tủ lạnh": return "refrigerator"
        case "Máy nước nóng": return "shower.fill"
        case "Ban công": return "house"
        case "View thành phố": return "building.2"
        case "Bồn tắm": return "bathtub.fill"
        case "Đồ vệ sinh cá nhân": return "waterbottle.fill"
        default: return "star.fill"
        }
    }
}

struct BookingDateSelectionView: View {
    let room: Room
    @Binding var checkInDate: Date
    @Binding var numberOfNights: Int
    @Environment(\.dismiss) private var dismiss
    
    let primaryColor = Color(hex: "b8860b")
    
    var body: some View {
        NavigationView {
            ScrollView {
                VStack(spacing: 20) {
                    // Date Selection
                    VStack(alignment: .leading, spacing: 12) {
                        Text("Chọn ngày")
                            .font(.headline)
                        
                        DatePicker(
                            "Ngày nhận phòng",
                            selection: $checkInDate,
                            in: Date()...,
                            displayedComponents: .date
                        )
                        .datePickerStyle(.graphical)
                        
                        HStack {
                            Text("Số đêm:")
                            Spacer()
                            HStack {
                                Button(action: { if numberOfNights > 1 { numberOfNights -= 1 } }) {
                                    Image(systemName: "minus.circle.fill")
                                        .foregroundColor(primaryColor)
                                }
                                
                                Text("\(numberOfNights)")
                                    .font(.headline)
                                    .frame(minWidth: 40)
                                
                                Button(action: { if numberOfNights < 30 { numberOfNights += 1 } }) {
                                    Image(systemName: "plus.circle.fill")
                                        .foregroundColor(primaryColor)
                                }
                            }
                        }
                        .padding(.top)
                    }
                    
                    // Price Summary
                    if let roomType = room.roomType {
                        VStack(alignment: .leading, spacing: 12) {
                            Text("Chi tiết giá")
                                .font(.headline)
                            
                            VStack(spacing: 8) {
                                HStack {
                                    Text("Giá phòng")
                                    Spacer()
                                    Text("\(Int(roomType.price).formattedWithSeparator)đ")
                                }
                                
                                HStack {
                                    Text("Số đêm")
                                    Spacer()
                                    Text("x \(numberOfNights)")
                                }
                                
                                Divider()
                                
                                HStack {
                                    Text("Tổng cộng")
                                        .fontWeight(.bold)
                                    Spacer()
                                    Text("\(Int(roomType.price * Double(numberOfNights)).formattedWithSeparator)đ")
                                        .fontWeight(.bold)
                                        .foregroundColor(primaryColor)
                                }
                            }
                            .font(.subheadline)
                        }
                    }
                    
                    // Booking Button
                    Button(action: {
                        // Handle booking action
                        dismiss()
                    }) {
                        Text("Xác nhận đặt phòng")
                            .font(.headline)
                            .foregroundColor(.white)
                            .frame(maxWidth: .infinity)
                            .frame(height: 50)
                            .background(primaryColor)
                            .cornerRadius(12)
                    }
                    .padding(.top)
                }
                .padding()
            }
            .navigationTitle("Đặt phòng")
            .navigationBarTitleDisplayMode(.inline)
        }
    }
}

#Preview {
    let roomType = RoomType(rTypeID: "SGL", typeName: "Single_Room", price: 100, maxGuests: 1, area: 20, services: nil, amenities: nil, figures: nil)
    let room = Room(id: "101A", roomStatus: "Available", rTypeID: "SGL", roomType: roomType, bookingDetails: nil)
    
    return RoomDetailView(room: room)
} 
