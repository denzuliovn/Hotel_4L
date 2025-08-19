import SwiftUI

struct PriceRangeSlider: View {
    @Binding var minValue: Double
    @Binding var maxValue: Double
    let minLimit: Double
    let maxLimit: Double
    let step: Double
    let primaryColor: Color
    
    init(minValue: Binding<Double>, maxValue: Binding<Double>, minLimit: Double, maxLimit: Double, step: Double, primaryColor: Color) {
        self._minValue = minValue
        self._maxValue = maxValue
        self.minLimit = minLimit
        self.maxLimit = maxLimit
        self.step = step
        self.primaryColor = primaryColor
    }
    
    var body: some View {
        GeometryReader { geometry in
            ZStack(alignment: .leading) {
                // Track background
                Rectangle()
                    .fill(Color.gray.opacity(0.2))
                    .frame(height: 4)
                
                // Selected range
                Rectangle()
                    .fill(primaryColor)
                    .frame(width: CGFloat((maxValue - minValue) / (maxLimit - minLimit)) * geometry.size.width,
                           height: 4)
                    .offset(x: CGFloat((minValue - minLimit) / (maxLimit - minLimit)) * geometry.size.width)
                
                // Min value knob
                Circle()
                    .fill(Color.white)
                    .frame(width: 24, height: 24)
                    .shadow(radius: 4)
                    .overlay(Circle().stroke(primaryColor, lineWidth: 2))
                    .offset(x: CGFloat((minValue - minLimit) / (maxLimit - minLimit)) * (geometry.size.width - 24))
                    .gesture(
                        DragGesture()
                            .onChanged { value in
                                let ratio = value.location.x / geometry.size.width
                                let newValue = (maxLimit - minLimit) * Double(ratio) + minLimit
                                let steppedValue = (newValue / step).rounded() * step
                                minValue = min(max(steppedValue, minLimit), maxValue - step)
                            }
                    )
                
                // Max value knob
                Circle()
                    .fill(Color.white)
                    .frame(width: 24, height: 24)
                    .shadow(radius: 4)
                    .overlay(Circle().stroke(primaryColor, lineWidth: 2))
                    .offset(x: CGFloat((maxValue - minLimit) / (maxLimit - minLimit)) * (geometry.size.width - 24))
                    .gesture(
                        DragGesture()
                            .onChanged { value in
                                let ratio = value.location.x / geometry.size.width
                                let newValue = (maxLimit - minLimit) * Double(ratio) + minLimit
                                let steppedValue = (newValue / step).rounded() * step
                                maxValue = max(min(steppedValue, maxLimit), minValue + step)
                            }
                    )
            }
            .frame(height: 24)
        }
        .frame(height: 24)
    }
}

#Preview {
    @State var minValue = 500000.0
    @State var maxValue = 5000000.0
    
    return PriceRangeSlider(
        minValue: .constant(minValue),
        maxValue: .constant(maxValue),
        minLimit: 500000,
        maxLimit: 10000000,
        step: 500000,
        primaryColor: Color(hex: "b8860b")
    )
} 