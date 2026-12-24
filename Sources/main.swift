import AppKit

let app = NSApplication.shared
app.setActivationPolicy(.accessory)
let prefs = UserDefaults.standard
let savedWidth = prefs.double(forKey: "width")
let frame = NSRect(origin: .zero, size: TimerView.size(width: savedWidth > 0 ? CGFloat(savedWidth) : 84))
let view = TimerView(frame: frame)

let panel = NSPanel(contentRect: frame, styleMask: [.borderless, .nonactivatingPanel], backing: .buffered, defer: false)
panel.level = .floating
panel.collectionBehavior = [.canJoinAllSpaces, .fullScreenAuxiliary]
panel.hidesOnDeactivate = false
panel.isOpaque = false
panel.hasShadow = false
panel.alphaValue = 0.8
panel.backgroundColor = .clear
panel.contentView = view
panel.ignoresMouseEvents = false
if let v = NSScreen.main?.visibleFrame {
    panel.setFrameOrigin(NSPoint(x: v.maxX - frame.width - 16, y: v.maxY - frame.height - 16))
}
// Go back to the last position (top-left corner), if it is still on a screen
if prefs.object(forKey: "left") != nil {
    let o = NSPoint(x: prefs.double(forKey: "left"), y: prefs.double(forKey: "top") - Double(frame.height))
    let center = NSPoint(x: o.x + frame.width / 2, y: o.y + frame.height / 2)
    if NSScreen.screens.contains(where: { $0.frame.contains(center) }) { panel.setFrameOrigin(o) }
}
let moveObserver = NotificationCenter.default.addObserver(forName: NSWindow.didMoveNotification, object: panel, queue: .main) { _ in view.savePlace() }
panel.orderFrontRegardless()
view.update()
let timer = Timer(timeInterval: 0.125, repeats: true) { _ in view.tick() }
timer.tolerance = 0.02
RunLoop.main.add(timer, forMode: .common)
app.run()
