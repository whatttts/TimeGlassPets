import AppKit

let app = NSApplication.shared
app.setActivationPolicy(.accessory)
let frame = NSRect(x: 0, y: 0, width: 84, height: 126)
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
    panel.setFrameOrigin(NSPoint(x: v.maxX - 100, y: v.maxY - 142))
}
// Remember the position (top-left corner)
let prefs = UserDefaults.standard
if prefs.object(forKey: "left") != nil {
    let o = NSPoint(x: prefs.double(forKey: "left"), y: prefs.double(forKey: "top") - 126)
    if NSScreen.screens.contains(where: { $0.frame.contains(NSRect(origin: o, size: frame.size)) }) { panel.setFrameOrigin(o) }
}
let moveObserver = NotificationCenter.default.addObserver(forName: NSWindow.didMoveNotification, object: panel, queue: .main) { _ in
    prefs.set(Double(panel.frame.minX), forKey: "left")
    prefs.set(Double(panel.frame.maxY), forKey: "top")
}
panel.orderFrontRegardless()
view.update()
let timer = Timer(timeInterval: 0.125, repeats: true) { _ in view.tick() }
timer.tolerance = 0.02
RunLoop.main.add(timer, forMode: .common)
app.run()
