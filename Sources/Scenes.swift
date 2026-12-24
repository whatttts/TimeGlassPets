import AppKit

/// Everything is drawn on a 140 x 210 canvas, with the clock text in the bottom 34.
let canvas = NSRect(x: 0, y: 0, width: 140, height: 210)

struct Sand {
    let name: String, colors: [NSColor], cap: NSColor, ear: NSColor
}
let sands: [Sand] = [
    Sand(name: L("Pastel", "파스텔"), colors: [rgb(0.74, 0.66, 0.98), rgb(1, 0.62, 0.76), rgb(1, 0.80, 0.70)], cap: rgb(1, 0.72, 0.80), ear: rgb(1, 0.52, 0.66)),
    Sand(name: L("Mint", "민트"), colors: [rgb(0.40, 0.80, 0.78), rgb(0.58, 0.90, 0.76), rgb(0.86, 0.97, 0.76)], cap: rgb(0.66, 0.90, 0.82), ear: rgb(0.36, 0.74, 0.68)),
    Sand(name: L("Ocean", "바다"), colors: [rgb(0.30, 0.42, 0.90), rgb(0.34, 0.68, 0.96), rgb(0.62, 0.92, 0.98)], cap: rgb(0.62, 0.80, 0.98), ear: rgb(0.32, 0.56, 0.92)),
    Sand(name: L("Sunset", "노을"), colors: [rgb(0.72, 0.32, 0.66), rgb(0.98, 0.48, 0.42), rgb(1, 0.78, 0.40)], cap: rgb(1, 0.68, 0.52), ear: rgb(0.92, 0.40, 0.42)),
    Sand(name: L("Gold", "금색"), colors: [rgb(0.90, 0.62, 0.20), rgb(0.98, 0.78, 0.32), rgb(1, 0.92, 0.60)], cap: rgb(0.98, 0.84, 0.50), ear: rgb(0.88, 0.62, 0.24)),
    Sand(name: L("Cherry blossom", "벚꽃"), colors: [rgb(0.98, 0.58, 0.70), rgb(1, 0.76, 0.84), rgb(1, 0.92, 0.94)], cap: rgb(1, 0.82, 0.88), ear: rgb(0.96, 0.54, 0.68)),
]

func drawHourglass(_ p: CGFloat, sand: Sand, flowing: Bool, shadow: NSShadow) {
    let cx: CGFloat = 70, top: CGFloat = 182, bottom: CGFloat = 42, neck: CGFloat = 112
    let w: CGFloat = 40, n: CGFloat = 2.5, half = top - neck
    let glass = NSBezierPath()
    func at(_ x: CGFloat, _ y: CGFloat) -> NSPoint { NSPoint(x: x, y: y) }
    glass.move(to: at(cx - w, top))
    glass.line(to: at(cx + w, top))
    glass.curve(to: at(cx + n, neck), controlPoint1: at(cx + w, top - 40), controlPoint2: at(cx + n, neck + 20))
    glass.curve(to: at(cx + w, bottom), controlPoint1: at(cx + n, neck - 20), controlPoint2: at(cx + w, bottom + 40))
    glass.line(to: at(cx - w, bottom))
    glass.curve(to: at(cx - n, neck), controlPoint1: at(cx - w, bottom + 40), controlPoint2: at(cx - n, neck - 20))
    glass.curve(to: at(cx - w, top), controlPoint1: at(cx - n, neck + 20), controlPoint2: at(cx - w, top - 40))
    glass.close()
    NSColor(white: 1, alpha: 0.1).setFill()
    glass.fill()

    NSGraphicsContext.saveGraphicsState()
    glass.addClip()
    let gradient = NSGradient(colors: sand.colors)!
    func fill(_ y: CGFloat, _ h: CGFloat) {
        guard h > 0 else { return }
        NSGraphicsContext.saveGraphicsState()
        NSRect(x: 0, y: y, width: 140, height: h).clip()
        gradient.draw(in: NSRect(x: 0, y: y < neck ? bottom : neck, width: 140, height: half), angle: 90)
        NSGraphicsContext.restoreGraphicsState()
    }
    let pile = (half - 8) * (1 - sqrt(1 - p))
    fill(neck, (half - 8) * sqrt(1 - p))
    fill(bottom, pile)
    if flowing && p < 1 { box(cx - 0.8, bottom + pile, 1.6, neck - bottom - pile, sand.colors[1]) }
    NSGraphicsContext.restoreGraphicsState()

    NSGraphicsContext.saveGraphicsState()
    shadow.set()
    NSColor(white: 1, alpha: 0.85).setStroke()
    glass.lineWidth = 2
    glass.stroke()
    NSGraphicsContext.restoreGraphicsState()
    // Caps, with cat ears on top
    for d: CGFloat in [-1, 1] {
        poly([(cx + d * 42, top + 4), (cx + d * 36, top + 20), (cx + d * 18, top + 4)], sand.cap)
        poly([(cx + d * 37, top + 6), (cx + d * 34.5, top + 15), (cx + d * 25, top + 6)], sand.ear)
    }
    for y in [top, bottom - 6] { box(cx - w - 6, y, 2 * w + 12, 6, sand.cap, radius: 3) }
}

/// The green drains out of a glass tree. Ornaments light up as the green drops below them, and the star lights up at the end.
func drawChristmas(_ p: CGFloat, shadow: NSShadow) {
    let cx: CGFloat = 64
    grouped(shadow) { oval(2, 32, 136, 18, rgb(0.95, 0.98, 1)) }
    let tiers: [(CGFloat, CGFloat, CGFloat, CGFloat)] = [(54, 50, 56, 0), (90, 40, 50, 0.12), (124, 29, 46, 0.24)]
    func tree(round: CGFloat, _ color: (CGFloat) -> NSColor) {
        for (y, w, h, shade) in tiers { poly([(cx - w, y), (cx + w, y), (cx, y + h)], color(shade), round: round) }
    }
    grouped(shadow) { box(cx - 6, 42, 12, 10, rgb(0.50, 0.33, 0.24), radius: 1) }
    // A glass tree: only the outline and a faint inside
    grouped(shadow) {
        tree(round: 8) { _ in NSColor(white: 1, alpha: 1) }
        let cg = NSGraphicsContext.current!.cgContext
        NSShadow().set()
        cg.setBlendMode(.destinationOut)
        tree(round: 5) { _ in .black }
        cg.setBlendMode(.normal)
    }
    let base: CGFloat = 51.5, level = base + (172.5 - base) * (1 - p)
    NSGraphicsContext.saveGraphicsState()
    NSRect(x: 0, y: base, width: 140, height: max(0, level - base)).clip()
    tree(round: 5) { mix(rgb(0.13, 0.45, 0.32), rgb(0.40, 0.75, 0.50), $0) }
    NSGraphicsContext.restoreGraphicsState()
    grouped(shadow) {
        for (y, w, _, _) in tiers {
            for i in -2...2 { oval(cx + CGFloat(i) * w * 0.42 - w * 0.2, y - 5, w * 0.4, 6.5, rgb(0.97, 0.99, 1)) }
        }
    }
    let spots: [(CGFloat, CGFloat)] = [(-32, 64), (-11, 63), (12, 65), (33, 63), (-20, 77), (3, 80), (22, 77),
                                       (-20, 101), (2, 100), (20, 104), (-9, 134), (9, 136)]
    let bulbs = [rgb(1, 0.36, 0.36), rgb(1, 0.82, 0.32), rgb(0.45, 0.80, 1), rgb(1, 0.60, 0.82)]
    for (i, s) in spots.enumerated() {
        let c = bulbs[i % bulbs.count], x = cx + s.0, y = s.1
        if y > level || p >= 1 {
            oval(x - 7, y - 7, 14, 14, c.withAlphaComponent(0.30))
            oval(x - 4, y - 4, 8, 8, c)
            oval(x - 2, y + 0.5, 2.6, 2.6, NSColor(white: 1, alpha: 0.9))
        } else {
            oval(x - 3.5, y - 3.5, 7, 7, mix(c, rgb(0.12, 0.28, 0.24), 0.68))
        }
    }
    let star = (0..<10).map { i -> (CGFloat, CGFloat) in
        let a = CGFloat(i) * .pi / 5 + .pi / 2, r: CGFloat = i % 2 == 0 ? 12 : 5.5
        return (cx + cos(a) * r, 174 + sin(a) * r)
    }
    if p >= 1 { oval(cx - 20, 154, 40, 40, rgb(1, 0.88, 0.40, 0.35)) }
    grouped(shadow) { poly(star, p >= 1 ? rgb(1, 0.90, 0.35) : rgb(0.90, 0.74, 0.38)) }

    func gift(_ x: CGFloat, _ y: CGFloat, _ w: CGFloat, _ h: CGFloat, _ c: NSColor, _ ribbon: NSColor) {
        grouped(shadow) {
            box(x, y, w, h, c, radius: 1.5)
            box(x - 1.5, y + h - 4, w + 3, 5, mix(c, .white, 0.18), radius: 1.5)
            box(x + w / 2 - 1.8, y, 3.6, h + 1, ribbon)
            let mid = x + w / 2, top = y + h + 1
            poly([(mid, top), (mid - 6, top + 5), (mid - 6, top)], ribbon); poly([(mid, top), (mid + 6, top + 5), (mid + 6, top)], ribbon)
        }
    }
    gift(27, 39, 20, 19, rgb(0.36, 0.56, 0.90), rgb(1, 0.95, 0.80))
    gift(6, 36, 22, 15, rgb(0.90, 0.30, 0.34), rgb(1, 0.85, 0.40))
    gift(46, 35, 17, 13, rgb(0.98, 0.78, 0.36), rgb(0.86, 0.26, 0.32))
}

/// Position of the framed view in the New Year theme.
let seaFrame = NSRect(x: 8, y: 36, width: 124, height: 166)

/// The sun sinks into the sea as the time runs out. Drawn inside `seaFrame`, which clips it.
func drawSea(_ p: CGFloat) {
    let horizon: CGFloat = 92, r: CGFloat = 25, cx: CGFloat = 70
    let sunY = 174 - p * (174 - (horizon - r - 2))
    NSGradient(colors: [mix(rgb(1, 0.86, 0.58), rgb(0.98, 0.52, 0.42), p), mix(rgb(1, 0.68, 0.56), rgb(0.66, 0.36, 0.60), p),
                        mix(rgb(0.70, 0.62, 0.88), rgb(0.22, 0.20, 0.46), p)])!
        .draw(in: NSRect(x: 0, y: horizon, width: 140, height: 112), angle: 90)
    NSGraphicsContext.saveGraphicsState()
    NSRect(x: 0, y: horizon, width: 140, height: 120).clip()
    for (extra, alpha) in [(16, 0.14), (8, 0.22)] as [(CGFloat, CGFloat)] {
        oval(cx - r - extra, sunY - r - extra, 2 * (r + extra), 2 * (r + extra), rgb(1, 0.90, 0.60, alpha))
    }
    oval(cx - r, sunY - r, 2 * r, 2 * r, mix(rgb(1, 0.46, 0.28), rgb(0.94, 0.24, 0.24), p))
    let hill = rgb(0.36, 0.27, 0.48)
    poly([(-6, horizon), (14, horizon + 17), (24, horizon + 11), (42, horizon)], hill)
    poly([(108, horizon), (126, horizon + 12), (146, horizon)], hill)
    NSGraphicsContext.restoreGraphicsState()

    NSGradient(starting: mix(rgb(0.16, 0.36, 0.62), rgb(0.10, 0.14, 0.36), p), ending: mix(rgb(0.98, 0.64, 0.52), rgb(0.50, 0.34, 0.58), p))!
        .draw(in: NSRect(x: 0, y: 30, width: 140, height: horizon - 30), angle: 90)
    let glow = rgb(1, 0.82, 0.52, 0.75 * (1 - p * 0.8))
    for i in 0..<6 {
        let y = horizon - 5 - CGFloat(i) * 7, w = 40 - CGFloat(i) * 4.5 + (i % 2 == 0 ? 6 : 0)
        box(cx - w / 2 + (i % 2 == 0 ? 2 : -3), y, w, 2.4, glow, radius: 1.2)
    }
    for (x, y, w) in [(16, 76, 16), (104, 80, 18), (22, 56, 22), (98, 60, 20), (54, 44, 26), (108, 44, 14)] as [(CGFloat, CGFloat, CGFloat)] {
        box(x, y, w, 1.6, NSColor(white: 1, alpha: 0.32), radius: 0.8)
    }
}
