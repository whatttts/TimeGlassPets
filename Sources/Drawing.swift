import AppKit

let korean = Locale.preferredLanguages.first?.hasPrefix("ko") ?? false
func L(_ en: String, _ ko: String) -> String { korean ? ko : en }

func rgb(_ r: CGFloat, _ g: CGFloat, _ b: CGFloat, _ a: CGFloat = 1) -> NSColor {
    NSColor(srgbRed: r, green: g, blue: b, alpha: a)
}
let ink = rgb(0.25, 0.17, 0.16)

func oval(_ x: CGFloat, _ y: CGFloat, _ w: CGFloat, _ h: CGFloat, _ c: NSColor) {
    c.setFill(); NSBezierPath(ovalIn: NSRect(x: x, y: y, width: w, height: h)).fill()
}
/// The same oval on both sides of x = 0; `x` is the left edge of the right-hand one.
func ovals(_ x: CGFloat, _ y: CGFloat, _ w: CGFloat, _ h: CGFloat, _ c: NSColor) {
    oval(x, y, w, h, c); oval(-x - w, y, w, h, c)
}
func box(_ x: CGFloat, _ y: CGFloat, _ w: CGFloat, _ h: CGFloat, _ c: NSColor, radius: CGFloat = 0) {
    c.setFill(); NSBezierPath(roundedRect: NSRect(x: x, y: y, width: w, height: h), xRadius: radius, yRadius: radius).fill()
}
func limb(_ x1: CGFloat, _ y1: CGFloat, _ x2: CGFloat, _ y2: CGFloat, _ w: CGFloat, _ c: NSColor) {
    let l = NSBezierPath()
    l.move(to: NSPoint(x: x1, y: y1)); l.line(to: NSPoint(x: x2, y: y2))
    l.lineWidth = w; l.lineCapStyle = .round
    c.setStroke(); l.stroke()
}
func poly(_ points: [(CGFloat, CGFloat)], _ c: NSColor, round: CGFloat = 2) {
    let t = NSBezierPath()
    for (i, p) in points.enumerated() {
        let q = NSPoint(x: p.0, y: p.1)
        if i == 0 { t.move(to: q) } else { t.line(to: q) }
    }
    t.close(); t.lineJoinStyle = .round; t.lineWidth = round
    c.set(); t.fill()
    if round > 0 { t.stroke() }
}
/// A polygon and its mirror image.
func polys(_ points: [(CGFloat, CGFloat)], _ c: NSColor) {
    poly(points, c); poly(points.map { (-$0.0, $0.1) }, c)
}
func mix(_ a: NSColor, _ b: NSColor, _ t: CGFloat) -> NSColor { a.blended(withFraction: min(1, max(0, t)), of: b)! }

/// Renders `area` (in canvas units) to an image with `scale` pixels per unit.
func picture(_ area: NSRect, scale: CGFloat, _ draw: (NSShadow) -> Void) -> CGImage {
    let rep = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: Int((area.width * scale).rounded(.up)),
                               pixelsHigh: Int((area.height * scale).rounded(.up)), bitsPerSample: 8, samplesPerPixel: 4,
                               hasAlpha: true, isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
    NSGraphicsContext.saveGraphicsState()
    let context = NSGraphicsContext(bitmapImageRep: rep)!
    NSGraphicsContext.current = context
    context.cgContext.scaleBy(x: scale, y: scale)
    context.cgContext.translateBy(x: -area.minX, y: -area.minY)
    // Shadow keeps shapes and text readable on light backgrounds. Blur is in pixels.
    let shadow = NSShadow()
    shadow.shadowColor = NSColor(white: 0, alpha: 0.8)
    shadow.shadowBlurRadius = 2 * scale
    draw(shadow)
    NSGraphicsContext.restoreGraphicsState()
    return rep.cgImage!
}
/// Draws a group as one shape, so the shadow follows its outline.
func grouped(_ shadow: NSShadow, _ draw: () -> Void) {
    NSGraphicsContext.saveGraphicsState()
    shadow.set()
    let cg = NSGraphicsContext.current!.cgContext
    cg.beginTransparencyLayer(auxiliaryInfo: nil)
    draw()
    cg.endTransparencyLayer()
    NSGraphicsContext.restoreGraphicsState()
}
