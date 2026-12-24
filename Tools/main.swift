// Renders the README pictures and the app iconset: render <docs dir> <iconset dir>
import AppKit

func bitmap(_ w: Int, _ h: Int, _ draw: () -> Void) -> NSBitmapImageRep {
    let rep = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: w, pixelsHigh: h, bitsPerSample: 8, samplesPerPixel: 4,
                               hasAlpha: true, isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
    NSGraphicsContext.saveGraphicsState()
    NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep: rep)
    NSGraphicsContext.current!.imageInterpolation = .high
    draw()
    NSGraphicsContext.restoreGraphicsState()
    return rep
}
func save(_ rep: NSBitmapImageRep, _ path: String) {
    try! rep.representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: path))
}
func background(_ r: NSRect) {
    NSGradient(starting: rgb(0.45, 0.40, 0.78), ending: rgb(0.98, 0.72, 0.80))!.draw(in: r, angle: 60)
}
func widget(_ theme: Theme, at seconds: Double, pet: String = "dog", sand: Int = 0, scale: Int = 3) -> NSBitmapImageRep {
    let v = TimerView(frame: NSRect(x: 0, y: 0, width: 140 * scale, height: 210 * scale))
    v.theme = theme; v.pet = pet; v.sand = sand; v.showTile = false; v.pixelScale = 1
    v.elapsedBefore = seconds
    v.update()
    return bitmap(140 * scale, 210 * scale) { v.layer!.render(in: NSGraphicsContext.current!.cgContext) }
}
func put(_ rep: NSBitmapImageRep, _ r: NSRect, from: NSRect = .zero) {
    rep.draw(in: r, from: from, operation: .sourceOver, fraction: 1, respectFlipped: false, hints: nil)
}

let args = CommandLine.arguments
save(bitmap(1200, 640) {
    background(NSRect(x: 0, y: 0, width: 1200, height: 640))
    put(widget(.hourglass, at: 1500.3), NSRect(x: 20, y: 35, width: 380, height: 570))
    put(widget(.christmas, at: 2100.3), NSRect(x: 410, y: 35, width: 380, height: 570))
    put(widget(.newYear, at: 1511.8), NSRect(x: 800, y: 35, width: 380, height: 570))
}, args[1] + "/screenshot.png")

// Every animal, going through the sand colors
save(bitmap(1260, 580) {
    background(NSRect(x: 0, y: 0, width: 1260, height: 580))
    for (i, p) in petNames.enumerated() {
        let row = i / 7, inRow = row == 0 ? 7 : 6
        let x = 630 - CGFloat(inRow) * 90 + CGFloat(i % 7) * 180
        put(widget(.hourglass, at: 1500.3, pet: p.id, sand: i % sands.count), NSRect(x: x, y: row == 0 ? 300 : 20, width: 180, height: 270))
    }
}, args[1] + "/animals.png")

// Icon: crop off the clock text below the glass
let big = widget(.hourglass, at: 1500.3, scale: 8)
let icon = bitmap(1024, 1024) {
    let plate = NSRect(x: 100, y: 100, width: 824, height: 824)
    NSBezierPath(roundedRect: plate, xRadius: 185, yRadius: 185).addClip()
    background(plate)
    put(big, NSRect(x: 243, y: 130, width: 602, height: 756), from: NSRect(x: 0, y: 34 * 8, width: 140 * 8, height: 176 * 8))
}
for size in [16, 32, 128, 256, 512] {
    for scale in [1, 2] {
        let px = size * scale
        save(bitmap(px, px) { put(icon, NSRect(x: 0, y: 0, width: px, height: px)) },
             "\(args[2])/icon_\(size)x\(size)\(scale == 2 ? "@2x" : "").png")
    }
}
