import AppKit

enum Theme: Int, CaseIterable {
    case hourglass, christmas, sunrise, confetti, rainbowSheep   // saved as numbers; add new ones at the end
    var name: String {
        switch self {
        case .hourglass: return "Hourglass"
        case .christmas: return "Christmas"
        case .sunrise: return "New Year Sunrise"
        case .confetti: return "New Year Confetti"
        case .rainbowSheep: return "New Year Sheep"
        }
    }
}

/// Each part is an image in its own layer. Parts are only redrawn when they change;
/// moving things (snow, fireworks, the waving arm) just move a layer or swap a cached image.
final class TimerView: NSView {
    let prefs = UserDefaults.standard
    var total: TimeInterval = 3600
    var elapsedBefore: TimeInterval = 0
    var startedAt: Date? = Date()
    var finished = false
    var theme: Theme
    var pet: String
    var sand: Int
    var showTile = true      // faint backing, so the whole widget can be grabbed
    var pixelScale: CGFloat = 2

    private let scene = CALayer(), sky = CALayer(), figure = CALayer(), clock = CALayer()
    private let rays = CALayer(), sun = CALayer(), sea = CALayer()   // inside `sky`
    private let fireworks = bursts.map { _ in CALayer() }
    private let flakes = (0..<12).map { _ in CALayer() }
    private var cache: [String: CGImage] = [:]
    private var shown: [ObjectIdentifier: String] = [:]
    private let grips = CAShapeLayer()   // corner marks, shown while the pointer is over the widget
    private var drag: (frame: NSRect, mouse: NSPoint, corner: NSPoint)?

    override init(frame: NSRect) {
        theme = Theme(rawValue: prefs.integer(forKey: "theme")) ?? .hourglass
        let saved = prefs.string(forKey: "pet") ?? "dog"
        pet = petNames.contains { $0.id == saved } ? saved : "dog"
        sand = min(max(0, prefs.integer(forKey: "sand")), sands.count - 1)
        if let m = prefs.object(forKey: "minutes") as? Int, TimerView.minutes.contains(m) { total = TimeInterval(m * 60) }
        super.init(frame: frame)
        layer = CALayer()
        wantsLayer = true
        sky.masksToBounds = true
        [rays, sun, sea].forEach(sky.addSublayer)
        ([scene, sky] + fireworks + [figure] + flakes + [clock, grips]).forEach(layer!.addSublayer)
        grips.fillColor = nil
        grips.strokeColor = NSColor(white: 1, alpha: 0.9).cgColor
        grips.lineCap = .round
        grips.shadowOpacity = 0.7; grips.shadowRadius = 1; grips.shadowOffset = .zero
        grips.isHidden = true
        addTrackingArea(NSTrackingArea(rect: .zero, options: [.mouseEnteredAndExited, .activeAlways, .inVisibleRect], owner: self))
    }
    required init?(coder: NSCoder) { fatalError() }

    var elapsed: TimeInterval {
        min(total, elapsedBefore + (startedAt.map { Date().timeIntervalSince($0) } ?? 0))
    }
    private var unit: CGFloat { frame.width / canvas.width }

    /// Shows a cached image, drawing it only if it isn't cached. `keep: false` is for one-off images.
    private func show(_ key: String, in target: CALayer, _ area: NSRect, keep: Bool = true, _ draw: (NSShadow) -> Void) {
        guard shown[ObjectIdentifier(target)] != key else { return }
        shown[ObjectIdentifier(target)] = key
        let image = cache[key] ?? picture(area, scale: unit * pixelScale, draw)
        if keep { cache[key] = image }
        target.contents = image
    }
    private func place(_ target: CALayer, _ area: NSRect) {
        let r = NSRect(x: area.minX * unit, y: area.minY * unit, width: area.width * unit, height: area.height * unit)
        if target.frame != r { target.frame = r }
    }

    func reset() { cache = [:]; shown = [:]; update() }

    func tick() {
        if !finished && elapsed >= total {
            finished = true
            elapsedBefore = total
            startedAt = nil
            NSSound(named: "Glass")?.play()
        }
        if startedAt != nil || finished { update() }
    }

    func update() {
        CATransaction.begin()
        CATransaction.setDisableActions(true)
        defer { CATransaction.commit() }
        let now = elapsed, t = finished ? now + Date().timeIntervalSinceReferenceDate.truncatingRemainder(dividingBy: 86400) : now
        let step = Int(now / total * 400), p = finished ? 1 : CGFloat(step) / 400
        let running = startedAt != nil

        place(scene, canvas)
        show("scene \(theme) \(sand) \(step) \(running)", in: scene, canvas, keep: false) { shadow in
            if showTile { box(0, 0, 140, 210, NSColor(white: 0.1, alpha: 0.06), radius: 18) }
            switch theme {
            case .hourglass: drawHourglass(p, sand: sands[sand], flowing: running, shadow: shadow)
            case .christmas: drawChristmas(p, shadow: shadow)
            case .confetti: drawConfetti(p, shadow: shadow)
            case .sunrise, .rainbowSheep: break
            }
        }

        sky.isHidden = theme != .sunrise
        if theme == .sunrise {
            place(sky, skyFrame)
            sky.cornerRadius = 16 * unit
            show("sky \(step)", in: sky, skyFrame, keep: false) { _ in drawSky(p) }
            func center(_ part: CALayer, _ area: NSRect) {
                let size = CGSize(width: area.width * unit, height: area.height * unit)
                if part.bounds.size != size { part.bounds.size = size }
                part.position = CGPoint(x: (70 - skyFrame.minX) * unit, y: (sunHeight(p) - skyFrame.minY) * unit)
            }
            center(rays, rayArea); center(sun, sunArea)
            show("rays \(step)", in: rays, rayArea, keep: false) { _ in drawRays(p) }
            show("sun \(step)", in: sun, sunArea, keep: false) { _ in drawSun(p) }
            rays.setAffineTransform(CGAffineTransform(rotationAngle: CGFloat((t * 0.15).truncatingRemainder(dividingBy: .pi / 6))))
            place(sea, seaFrame.offsetBy(dx: -skyFrame.minX, dy: -skyFrame.minY))
            show("sea \(step)", in: sea, seaFrame, keep: false) { _ in drawSea(p) }
        }

        // Waves for 1.5s every 5s, and nonstop when finished
        let phase = t.truncatingRemainder(dividingBy: 5)
        let waving = finished || (running && phase < 1.5)
        let swing = waving ? Int((sin(phase * 4 * .pi / 1.5) * 3).rounded()) : 9
        // The big sheep hops instead: high when finished
        let hop = !waving ? 0 : CGFloat(abs(sin(phase * 2 * .pi / 1.5))) * (finished ? 7 : 2.5)
        switch theme {
        case .hourglass, .christmas:
            let who = theme == .christmas ? "santa" : pet
            place(figure, petArea.offsetBy(dx: 110, dy: 37))
            show("\(who) \(swing)", in: figure, petArea) { shadow in
                grouped(shadow) { drawPet(who, arm: swing == 9 ? -0.9 : 0.75 + CGFloat(swing) / 3 * 0.4) }
            }
        case .sunrise, .confetti:
            place(figure, partySheepArea.offsetBy(dx: 114, dy: 59))
            show("party sheep \(swing)", in: figure, partySheepArea) { shadow in
                grouped(shadow) { drawPartySheep(arm: swing == 9 ? -0.7 : 0.5 + CGFloat(swing) / 3 * 0.4) }
            }
        case .rainbowSheep:
            place(figure, canvas.offsetBy(dx: 6, dy: hop))
            show("rainbow sheep \(step)", in: figure, canvas, keep: false) { drawRainbowSheep(p, shadow: $0) }
        }

        for (i, flake) in flakes.enumerated() {
            let k = Double(i)
            switch theme {
            case .christmas:
                let size = 7 + CGFloat(i % 3) * 2
                let fall = (t * (9 + Double(i % 4) * 2) + k * 47).truncatingRemainder(dividingBy: 164)
                let x = (k * 53).truncatingRemainder(dividingBy: 128) + 4 + sin(t * 0.8 + k) * 4
                flake.isHidden = false
                place(flake, NSRect(x: CGFloat(x), y: 200 - CGFloat(fall), width: size, height: size))
                show("flake", in: flake, NSRect(x: 0, y: 0, width: 11, height: 11)) { shadow in
                    shadow.shadowColor = rgb(0.25, 0.40, 0.65, 0.8)
                    grouped(shadow) { oval(2.5, 2.5, 6, 6, .white) }
                }
            case .confetti:   // pieces falling through the neck
                let y = 104 + CGFloat((t * 50 + k * 11).truncatingRemainder(dividingBy: 66))
                flake.isHidden = i >= 6 || finished || !running || y > confettiTop(p) - 2
                if flake.isHidden { continue }
                place(flake, NSRect(x: 60 + CGFloat(sin(k * 2 + t * 3)) * 1.5, y: 206 - y, width: 4, height: 4))
                show("piece \(i % 5)", in: flake, NSRect(x: 0, y: 0, width: 4, height: 4)) { _ in box(0, 0, 4, 4, party[i % 5]) }
            case .rainbowSheep:   // bubbles rising beside and below the face
                let beside = i % 2 == 0, low: CGFloat = beside ? 56 : 50, high: CGFloat = beside ? 116 : 76
                let x = beside ? [26, 36, 98, 106, 31, 101][i / 2] : [50, 58, 72, 80, 65, 86][i / 2] as CGFloat
                let y = low + CGFloat((t * (6 + Double(i % 3) * 2) + k * 27).truncatingRemainder(dividingBy: Double(high - low)))
                flake.isHidden = y > 38 + 115 * p - 5
                if flake.isHidden { continue }
                place(flake, NSRect(x: x + 4, y: y + hop, width: 4, height: 4))
                show("bubble", in: flake, NSRect(x: 0, y: 0, width: 4, height: 4)) { _ in dot(2, 2, 1.8, NSColor(white: 1, alpha: 0.8)) }
            case .hourglass, .sunrise: flake.isHidden = true
            }
        }

        // Each firework is one image that grows and fades
        for (i, f) in fireworks.enumerated() {
            f.isHidden = !finished || theme == .hourglass || theme == .christmas
            if f.isHidden { continue }
            let b = bursts[i], k = CGFloat((t * 0.45 + Double(i) * 0.23).truncatingRemainder(dividingBy: 1))
            let r = b.r * (1 - pow(1 - k, 3)) * 20 / 18
            place(f, NSRect(x: b.x - r, y: b.y - r, width: 2 * r, height: 2 * r))
            f.opacity = Float(k < 0.7 ? 1 : (1 - k) / 0.3)
            show("burst \(i)", in: f, burstArea) { _ in drawBurst(party[i]) }
        }

        let left = Int((total - now).rounded(.up))
        var text = String(format: "%02d:%02d", left / 60, left % 60)
        if finished {
            switch theme {
            case .hourglass: text = "Done!"
            case .christmas: text = "Merry Christmas!"
            case .sunrise, .confetti, .rainbowSheep: text = "Happy New Year!"
            }
        } else if !running { text = "Ⅱ " + text }
        let area = NSRect(x: 0, y: 0, width: 140, height: 34)
        place(clock, area)
        show("clock \(text)", in: clock, area, keep: false) { shadow in
            var size: CGFloat = 20, s = NSAttributedString()
            repeat {
                s = NSAttributedString(string: text, attributes: [
                    .font: NSFont.monospacedDigitSystemFont(ofSize: size, weight: .semibold), .foregroundColor: NSColor.white, .shadow: shadow])
                size -= 1
            } while s.size().width > 132 && size > 8
            s.draw(at: NSPoint(x: 70 - s.size().width / 2, y: 19 - s.size().height / 2))
        }
    }

    override func viewDidChangeBackingProperties() {
        super.viewDidChangeBackingProperties()
        if let s = window?.backingScaleFactor, s != pixelScale { pixelScale = s; reset() }
    }

    @objc func toggle() {
        if finished { restart(); return }
        if startedAt != nil { elapsedBefore = elapsed; startedAt = nil } else { startedAt = Date() }
        update()
    }
    @objc func restart() { elapsedBefore = 0; startedAt = Date(); finished = false; update() }
    static let minutes = 1...600
    static let presets = [15, 30, 60, 90, 120]
    @objc func setMinutes(_ item: NSMenuItem) { start(minutes: item.tag) }
    func start(minutes m: Int) {
        total = TimeInterval(m * 60)
        prefs.set(m, forKey: "minutes")
        restart()
    }
    /// Reads whole minutes ("45") or hours and minutes ("1:30").
    static func parseMinutes(_ text: String) -> Int? {
        let parts = text.trimmingCharacters(in: .whitespaces).split(separator: ":", omittingEmptySubsequences: false).map { Int($0) }
        var m: Int?
        if parts.count == 1 { m = parts[0] }
        if parts.count == 2, let h = parts[0], let r = parts[1], (0...10).contains(h), (0..<60).contains(r) { m = h * 60 + r }
        return m.flatMap { minutes.contains($0) ? $0 : nil }
    }
    @objc func askMinutes() {
        let alert = NSAlert(), field = NSTextField(frame: NSRect(x: 0, y: 0, width: 200, height: 24))
        alert.messageText = "How long?"
        alert.informativeText = "Enter minutes from 1 to 600, like 45, or hours and minutes, like 1:30."
        alert.addButton(withTitle: "Start")
        alert.addButton(withTitle: "Cancel")
        field.stringValue = String(Int(total) / 60)
        alert.accessoryView = field
        alert.window.initialFirstResponder = field
        alert.window.level = .modalPanel
        NSApp.activate(ignoringOtherApps: true)
        while alert.runModal() == .alertFirstButtonReturn {
            if let m = TimerView.parseMinutes(field.stringValue) { start(minutes: m); return }
            NSSound.beep()
            field.selectText(nil)
        }
    }
    @objc func setTheme(_ item: NSMenuItem) { theme = Theme(rawValue: item.tag)!; prefs.set(item.tag, forKey: "theme"); reset() }
    @objc func setSand(_ item: NSMenuItem) { sand = item.tag; prefs.set(sand, forKey: "sand"); reset() }
    @objc func setPet(_ item: NSMenuItem) { pet = petNames[item.tag].id; prefs.set(pet, forKey: "pet"); reset() }

    // MARK: Size

    static let widths: ClosedRange<CGFloat> = 56...420
    static func size(width: CGFloat) -> NSSize {
        let w = min(max(width, widths.lowerBound), widths.upperBound).rounded()
        return NSSize(width: w, height: (w * canvas.height / canvas.width).rounded())
    }
    /// Which corner a point is on (-1 or 1 on each axis), if any.
    func corner(at p: NSPoint) -> NSPoint? {
        let reach = min(24, max(14, bounds.width * 0.14))
        let x: CGFloat = p.x < reach ? -1 : p.x > bounds.width - reach ? 1 : 0
        let y: CGFloat = p.y < reach ? -1 : p.y > bounds.height - reach ? 1 : 0
        return x != 0 && y != 0 ? NSPoint(x: x, y: y) : nil
    }
    /// The frame after dragging `corner` by (dx, dy). Keeps the shape, and the opposite corner in place.
    static func resized(_ f: NSRect, corner: NSPoint, dx: CGFloat, dy: CGFloat) -> NSRect {
        let k = canvas.height / canvas.width
        let s = size(width: f.width + (dx * corner.x + dy * corner.y * k) / (1 + k * k))
        return NSRect(x: corner.x > 0 ? f.minX : f.maxX - s.width, y: corner.y > 0 ? f.minY : f.maxY - s.height, width: s.width, height: s.height)
    }
    func savePlace() {
        guard let f = window?.frame else { return }
        prefs.set(Double(f.minX), forKey: "left")
        prefs.set(Double(f.maxY), forKey: "top")
        prefs.set(Double(f.width), forKey: "width")
    }
    /// Resizes around the center, staying on the screen.
    @objc func setWidth(_ item: NSMenuItem) {
        guard let w = window else { return }
        let s = TimerView.size(width: CGFloat(item.tag))
        var r = NSRect(x: w.frame.midX - s.width / 2, y: w.frame.midY - s.height / 2, width: s.width, height: s.height)
        if let v = w.screen?.visibleFrame {
            r.origin.x = max(v.minX, min(r.minX, v.maxX - r.width))
            r.origin.y = max(v.minY, min(r.minY, v.maxY - r.height))
        }
        w.setFrame(r, display: true)
        savePlace(); reset()
    }
    override func setFrameSize(_ newSize: NSSize) {
        super.setFrameSize(newSize)
        guard layer != nil else { return }
        update()   // stretches the current images; they are redrawn sharply when the drag ends
        CATransaction.begin()
        CATransaction.setDisableActions(true)
        let inset: CGFloat = 3, arm = max(5, bounds.width * 0.07), path = CGMutablePath()
        for (x, sx) in [(inset, 1), (bounds.width - inset, -1)] as [(CGFloat, CGFloat)] {
            for (y, sy) in [(inset, 1), (bounds.height - inset, -1)] as [(CGFloat, CGFloat)] {
                path.move(to: CGPoint(x: x + arm * sx, y: y)); path.addLine(to: CGPoint(x: x, y: y)); path.addLine(to: CGPoint(x: x, y: y + arm * sy))
            }
        }
        grips.path = path
        grips.lineWidth = max(1.5, bounds.width * 0.012)
        CATransaction.commit()
    }
    override func mouseEntered(with event: NSEvent) { grips.isHidden = false }
    override func mouseExited(with event: NSEvent) { if drag == nil { grips.isHidden = true } }

    override func acceptsFirstMouse(for event: NSEvent?) -> Bool { true }
    override func mouseDown(with event: NSEvent) {
        if event.clickCount == 2 { toggle(); return }
        if let c = corner(at: convert(event.locationInWindow, from: nil)), let w = window {
            drag = (w.frame, NSEvent.mouseLocation, c)
        } else { window?.performDrag(with: event) }
    }
    override func mouseDragged(with event: NSEvent) {
        guard let d = drag else { return }
        let m = NSEvent.mouseLocation
        window?.setFrame(TimerView.resized(d.frame, corner: d.corner, dx: m.x - d.mouse.x, dy: m.y - d.mouse.y), display: true)
    }
    override func mouseUp(with event: NSEvent) {
        guard drag != nil else { return }
        drag = nil
        savePlace(); reset()
        if !bounds.contains(convert(event.locationInWindow, from: nil)) { grips.isHidden = true }
    }
    override func menu(for event: NSEvent) -> NSMenu? {
        let m = NSMenu()
        func add(_ menu: NSMenu, _ title: String, _ action: Selector, _ tag: Int = 0, on: Bool = false) {
            let i = menu.addItem(withTitle: title, action: action, keyEquivalent: "")
            i.target = self; i.tag = tag; i.state = on ? .on : .off
        }
        func submenu(_ title: String, _ fill: (NSMenu) -> Void) {
            let sub = NSMenu()
            fill(sub)
            m.addItem(withTitle: title, action: nil, keyEquivalent: "").submenu = sub
        }
        add(m, startedAt == nil ? "Start" : "Pause", #selector(toggle))
        add(m, "Restart", #selector(restart))
        m.addItem(.separator())
        for (t, name) in [(15, "15 minutes"), (30, "30 minutes"), (60, "1 hour"), (90, "1 hour 30 minutes"), (120, "2 hours")] {
            add(m, name, #selector(setMinutes(_:)), t, on: Int(total) == t * 60)
        }
        let now = Int(total) / 60, custom = !TimerView.presets.contains(now)
        add(m, "Custom…" + (custom ? " (\(now) min)" : ""), #selector(askMinutes), on: custom)
        m.addItem(.separator())
        submenu("Theme") { sub in
            for t in Theme.allCases { add(sub, t.name, #selector(setTheme(_:)), t.rawValue, on: t == theme) }
        }
        submenu("Size") { sub in
            for (w, name) in [(60, "Small"), (84, "Medium"), (126, "Large"), (210, "Extra large")] {
                add(sub, name, #selector(setWidth(_:)), w, on: Int(frame.width) == w)
            }
        }
        if theme == .hourglass {
            submenu("Sand color") { sub in
                for (i, s) in sands.enumerated() { add(sub, s.name, #selector(setSand(_:)), i, on: i == sand) }
            }
            submenu("Animal") { sub in
                for (i, a) in petNames.enumerated() { add(sub, a.name, #selector(setPet(_:)), i, on: a.id == pet) }
            }
        }
        m.addItem(.separator())
        m.addItem(withTitle: "Quit", action: #selector(NSApplication.terminate(_:)), keyEquivalent: "").target = NSApp
        return m
    }
}
