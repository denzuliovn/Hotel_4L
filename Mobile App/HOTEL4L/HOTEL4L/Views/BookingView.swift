import SwiftUI

struct BookingView: View {
    @StateObject private var viewModel = BookingViewModel()
    @Environment(\.presentationMode) var presentationMode
    let primaryColor = Color(hex: "b8860b")
    
    let room: Room
    
    var body: some View {
        ScrollView {
            VStack(spacing: 20) {
                // Room Info
                GroupBox(label: Text("Thông tin phòng").bold()) {
                    VStack(alignment: .leading, spacing: 12) {
                        Text(room.roomType?.typeName ?? "")
                            .font(.title2)
                            .bold()
                        Text("Số phòng: \(room.id)")
                            .foregroundColor(.gray)
                        Text("Giá: \(Int(room.roomType?.price ?? 0).formattedWithSeparator)đ/ngày")
                            .foregroundColor(primaryColor)
                    }
                    .padding(.vertical, 8)
                }
                
                // Booking Dates
                GroupBox(label: Text("Thời gian đặt phòng").bold()) {
                    VStack {
                        DatePicker("Ngày check-in",
                                 selection: $viewModel.checkInDate,
                                 in: Date()...,
                                 displayedComponents: [.date])
                        
                        DatePicker("Ngày check-out",
                                 selection: $viewModel.checkOutDate,
                                 in: viewModel.checkInDate...,
                                 displayedComponents: [.date])
                    }
                    .padding(.vertical, 8)
                }
                
                // Customer Info
                GroupBox(label: Text("Thông tin khách hàng").bold()) {
                    VStack(spacing: 16) {
                        TextField("Họ tên", text: $viewModel.customerName)
                            .textFieldStyle(RoundedBorderTextFieldStyle())
                        
                        Picker("Giới tính", selection: $viewModel.gender) {
                            Text("Nam").tag("Male")
                            Text("Nữ").tag("Female")
                        }
                        .pickerStyle(SegmentedPickerStyle())
                        
                        TextField("Email", text: $viewModel.email)
                            .textFieldStyle(RoundedBorderTextFieldStyle())
                            .keyboardType(.emailAddress)
                        
                        TextField("Số điện thoại", text: $viewModel.phone)
                            .textFieldStyle(RoundedBorderTextFieldStyle())
                            .keyboardType(.phonePad)
                        
                        TextField("Địa chỉ", text: $viewModel.address)
                            .textFieldStyle(RoundedBorderTextFieldStyle())
                        
                        TextField("CMND/CCCD", text: $viewModel.idCard)
                            .textFieldStyle(RoundedBorderTextFieldStyle())
                            .keyboardType(.numberPad)
                        
                        DatePicker("Ngày sinh",
                                 selection: $viewModel.dateOfBirth,
                                 in: ...Date(),
                                 displayedComponents: [.date])
                    }
                    .padding(.vertical, 8)
                }
                
                // Booking Button
                Button(action: {
                    Task {
                        await viewModel.createBooking(
                            roomID: room.id,
                            pricePerDay: room.roomType?.price ?? 0
                        )
                    }
                }) {
                    if viewModel.isLoading {
                        ProgressView()
                            .progressViewStyle(CircularProgressViewStyle(tint: .white))
                    } else {
                        Text("Đặt phòng")
                            .fontWeight(.semibold)
                    }
                }
                .frame(maxWidth: .infinity)
                .padding()
                .background(primaryColor)
                .foregroundColor(.white)
                .cornerRadius(10)
                .disabled(!viewModel.isFormValid || viewModel.isLoading)
            }
            .padding()
        }
        .navigationTitle("Đặt phòng")
        .onAppear {
            viewModel.loadCurrentUserInfo()
        }
        .alert("Lỗi", isPresented: Binding(
            get: { viewModel.error != nil },
            set: { if !$0 { viewModel.error = nil } }
        )) {
            Button("OK", role: .cancel) {}
        } message: {
            Text(viewModel.error?.localizedDescription ?? "")
        }
        .alert("Thành công", isPresented: $viewModel.bookingSuccess) {
            Button("OK") {
                presentationMode.wrappedValue.dismiss()
            }
        } message: {
            Text("Đặt phòng thành công!")
        }
    }
} 