import SwiftUI

struct FilterView: View {
    @Environment(\.presentationMode) var presentationMode
    @StateObject private var roomService = RoomService.shared
    let primaryColor = Color(hex: "b8860b")
    let backgroundColor = Color(hex: "F5F5F5")
    let surfaceColor = Color.white
    
    @State private var minPrice: Double = 0
    @State private var maxPrice: Double = 1000000
    @State private var selectedAmenities: Set<String> = []
    @State private var selectedRoomTypeID: String?
    @State private var selectedMaxOccupancy: Int = 2
    
    var body: some View {
        NavigationView {
            ZStack(alignment: .bottom) {
                ScrollView {
                    VStack(spacing: 24) {
                        // Room Type Section
                        filterSection(title: "Loại phòng", icon: "bed.double.circle.fill") {
                            LazyVGrid(columns: [
                                GridItem(.flexible()),
                                GridItem(.flexible())
                            ], spacing: 12) {
                                ForEach(roomService.roomTypes, id: \.rTypeID) { type in
                                    roomTypeButton(type)
                                }
                            }
                        }
                        
                        // Price Range Section
                        filterSection(title: "Khoảng giá", icon: "dollarsign.circle.fill") {
                            VStack(spacing: 15) {
                                HStack {
                                    Text("\(Int(minPrice).formattedWithSeparator)đ")
                                        .font(.subheadline)
                                    Spacer()
                                    Text("\(Int(maxPrice).formattedWithSeparator)đ")
                                        .font(.subheadline)
                                }
                                
                                // Price Slider
                                RangeSlider(
                                    minValue: $minPrice,
                                    maxValue: $maxPrice,
                                    minLimit: 0,
                                    maxLimit: 1000000,
                                    step: 100000
                                )
                                .frame(height: 30)
                            }
                        }
                        
                        // Number of Guests Section
                        filterSection(title: "Số người", icon: "person.2.circle.fill") {
                            HStack {
                                Text("\(selectedMaxOccupancy) người")
                                    .font(.title3)
                                    .fontWeight(.medium)
                                Spacer()
                                HStack(spacing: 16) {
                                    Button(action: {
                                        if selectedMaxOccupancy > 1 {
                                            selectedMaxOccupancy -= 1
                                        }
                                    }) {
                                        Image(systemName: "minus.circle.fill")
                                            .font(.title2)
                                            .foregroundColor(selectedMaxOccupancy > 1 ? primaryColor : .gray)
                                    }
                                    
                                    Button(action: {
                                        if selectedMaxOccupancy < 10 {
                                            selectedMaxOccupancy += 1
                                        }
                                    }) {
                                        Image(systemName: "plus.circle.fill")
                                            .font(.title2)
                                            .foregroundColor(selectedMaxOccupancy < 10 ? primaryColor : .gray)
                                    }
                                }
                            }
                        }
                        
                        // Padding for bottom button
                        Color.clear.frame(height: 80)
                    }
                    .padding()
                }
                .background(backgroundColor)
                
                // Fixed Search Button at bottom
                VStack(spacing: 0) {
                    Divider()
                    Button(action: {
                        presentationMode.wrappedValue.dismiss()
                    }) {
                        HStack {
                            Image(systemName: "magnifyingglass")
                            Text("Tìm phòng")
                        }
                        .font(.headline)
                        .foregroundColor(.white)
                        .frame(maxWidth: .infinity)
                        .padding()
                        .background(primaryColor)
                        .cornerRadius(12)
                        .padding()
                    }
                    .background(surfaceColor)
                }
            }
            .navigationTitle("Bộ lọc")
            .navigationBarTitleDisplayMode(.inline)
            .navigationBarItems(
                leading: Button(action: {
                    presentationMode.wrappedValue.dismiss()
                }) {
                    Image(systemName: "xmark.circle.fill")
                        .foregroundColor(primaryColor)
                        .imageScale(.large)
                }
            )
            .task {
                await roomService.fetchRoomTypes()
            }
        }
    }
    
    private func filterSection<Content: View>(title: String, icon: String, @ViewBuilder content: () -> Content) -> some View {
        VStack(alignment: .leading, spacing: 16) {
            HStack(spacing: 8) {
                Image(systemName: icon)
                    .foregroundColor(primaryColor)
                Text(title)
                    .font(.headline)
            }
            content()
        }
        .padding()
        .background(surfaceColor)
        .cornerRadius(12)
        .shadow(color: Color.black.opacity(0.05), radius: 5)
    }
    
    private func roomTypeButton(_ type: RoomType) -> some View {
        Button(action: {
            selectedRoomTypeID = (selectedRoomTypeID == type.rTypeID) ? nil : type.rTypeID
        }) {
            HStack {
                Image(systemName: selectedRoomTypeID == type.rTypeID ? "checkmark.circle.fill" : "circle")
                    .foregroundColor(selectedRoomTypeID == type.rTypeID ? primaryColor : .gray)
                Text(type.displayName)
                    .foregroundColor(selectedRoomTypeID == type.rTypeID ? primaryColor : .primary)
            }
            .padding()
            .frame(maxWidth: .infinity)
            .background(
                RoundedRectangle(cornerRadius: 8)
                    .stroke(selectedRoomTypeID == type.rTypeID ? primaryColor : Color.gray.opacity(0.3))
            )
        }
    }
}

// MARK: - Range Slider
struct RangeSlider: View {
    @Binding var minValue: Double
    @Binding var maxValue: Double
    let minLimit: Double
    let maxLimit: Double
    let step: Double
    
    @State private var sliderHeight: CGFloat = 6
    @State private var knobRadius: CGFloat = 18
    
    var body: some View {
        GeometryReader { geometry in
            ZStack(alignment: .leading) {
                // Track
                RoundedRectangle(cornerRadius: sliderHeight / 2)
                    .fill(Color.gray.opacity(0.2))
                    .frame(height: sliderHeight)
                
                // Selected range
                RoundedRectangle(cornerRadius: sliderHeight / 2)
                    .fill(Color(hex: "b8860b"))
                    .frame(width: CGFloat((maxValue - minValue) / (maxLimit - minLimit)) * geometry.size.width,
                           height: sliderHeight)
                    .offset(x: CGFloat((minValue - minLimit) / (maxLimit - minLimit)) * geometry.size.width)
                
                // Min Knob
                Circle()
                    .fill(Color.white)
                    .frame(width: knobRadius * 2, height: knobRadius * 2)
                    .shadow(color: .black.opacity(0.15), radius: 8, x: 0, y: 0)
                    .overlay(
                        Circle()
                            .stroke(Color(hex: "b8860b"), lineWidth: 3)
                    )
                    .offset(x: CGFloat((minValue - minLimit) / (maxLimit - minLimit)) * geometry.size.width - knobRadius)
                    .gesture(
                        DragGesture()
                            .onChanged { value in
                                updateMinValue(with: value, in: geometry)
                            }
                    )
                
                // Max Knob
                Circle()
                    .fill(Color.white)
                    .frame(width: knobRadius * 2, height: knobRadius * 2)
                    .shadow(color: .black.opacity(0.15), radius: 8, x: 0, y: 0)
                    .overlay(
                        Circle()
                            .stroke(Color(hex: "b8860b"), lineWidth: 3)
                    )
                    .offset(x: CGFloat((maxValue - minLimit) / (maxLimit - minLimit)) * geometry.size.width - knobRadius)
                    .gesture(
                        DragGesture()
                            .onChanged { value in
                                updateMaxValue(with: value, in: geometry)
                            }
                    )
            }
            .padding(.horizontal, knobRadius)
        }
    }
    
    private func updateMinValue(with gesture: DragGesture.Value, in geometry: GeometryProxy) {
        let width = geometry.size.width - knobRadius * 2
        
        // Calculate new position
        let dragPosition = gesture.location.x
        let newRatio = max(0, min(dragPosition / width, 1))
        let newValue = minLimit + (maxLimit - minLimit) * Double(newRatio)
        
        // Step calculation
        let steppedValue = round(newValue / step) * step
        
        // Apply constraints
        minValue = min(max(steppedValue, minLimit), maxValue - step)
    }
    
    private func updateMaxValue(with gesture: DragGesture.Value, in geometry: GeometryProxy) {
        let width = geometry.size.width - knobRadius * 2
        
        // Calculate new position
        let dragPosition = gesture.location.x
        let newRatio = max(0, min(dragPosition / width, 1))
        let newValue = minLimit + (maxLimit - minLimit) * Double(newRatio)
        
        // Step calculation
        let steppedValue = round(newValue / step) * step
        
        // Apply constraints
        maxValue = max(min(steppedValue, maxLimit), minValue + step)
    }
}

#Preview {
    FilterView()
} 
