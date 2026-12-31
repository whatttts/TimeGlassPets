import AppKit

/// Everything is drawn on a 140 x 210 canvas, with the clock text in the bottom 34.
let canvas = NSRect(x: 0, y: 0, width: 140, height: 210)

struct Sand {
    let name: String, colors: [NSColor], cap: NSColor, ear: NSColor
}
let sands: [Sand] = [
    Sand(name: "Pastel", colors: [rgb(0.74, 0.66, 0.98), rgb(1, 0.62, 0.76), rgb(1, 0.80, 0.70)], cap: rgb(1, 0.72, 0.80), ear: rgb(1, 0.52, 0.66)),
    Sand(name: "Mint", colors: [rgb(0.40, 0.80, 0.78), rgb(0.58, 0.90, 0.76), rgb(0.86, 0.97, 0.76)], cap: rgb(0.66, 0.90, 0.82), ear: rgb(0.36, 0.74, 0.68)),
    Sand(name: "Ocean", colors: [rgb(0.30, 0.42, 0.90), rgb(0.34, 0.68, 0.96), rgb(0.62, 0.92, 0.98)], cap: rgb(0.62, 0.80, 0.98), ear: rgb(0.32, 0.56, 0.92)),
    Sand(name: "Sunset", colors: [rgb(0.72, 0.32, 0.66), rgb(0.98, 0.48, 0.42), rgb(1, 0.78, 0.40)], cap: rgb(1, 0.68, 0.52), ear: rgb(0.92, 0.40, 0.42)),
    Sand(name: "Gold", colors: [rgb(0.90, 0.62, 0.20), rgb(0.98, 0.78, 0.32), rgb(1, 0.92, 0.60)], cap: rgb(0.98, 0.84, 0.50), ear: rgb(0.88, 0.62, 0.24)),
    Sand(name: "Cherry blossom", colors: [rgb(0.98, 0.58, 0.70), rgb(1, 0.76, 0.84), rgb(1, 0.92, 0.94)], cap: rgb(1, 0.82, 0.88), ear: rgb(0.96, 0.54, 0.68)),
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

// MARK: New Year. These are drawn with y growing downward from the top of the canvas.

/// Draws with y growing downward, from a line `height` above the origin.
func flipped(_ height: CGFloat = 210, _ draw: () -> Void) {
    NSGraphicsContext.saveGraphicsState()
    let cg = NSGraphicsContext.current!.cgContext
    cg.translateBy(x: 0, y: height)
    cg.scaleBy(x: 1, y: -1)
    draw()
    NSGraphicsContext.restoreGraphicsState()
}
func dot(_ x: CGFloat, _ y: CGFloat, _ r: CGFloat, _ c: NSColor, _ ry: CGFloat? = nil) {
    oval(x - r, y - (ry ?? r), 2 * r, 2 * (ry ?? r), c)
}
func arc(_ x: CGFloat, _ y: CGFloat, _ r: CGFloat, _ from: CGFloat, _ to: CGFloat, _ w: CGFloat, _ c: NSColor) {
    let a = NSBezierPath()
    a.appendArc(withCenter: NSPoint(x: x, y: y), radius: r, startAngle: from, endAngle: to)
    a.lineWidth = w; a.lineCapStyle = .round
    c.setStroke(); a.stroke()
}
let party = [rgb(1, 0.42, 0.55), rgb(1, 0.83, 0.30), rgb(0.37, 0.83, 1), rgb(0.69, 0.55, 1), rgb(0.48, 0.90, 0.58)]
let gold = party[1]

/// Top of the confetti pile at the bottom of the glass (y grows downward).
func confettiTop(_ p: CGFloat) -> CGFloat { 168 - 54 * pow(p, 0.8) }

/// An hourglass in a party hat; confetti drops from the top half to the bottom half, piece by piece.
func drawConfetti(_ p: CGFloat, shadow: NSShadow) {
    flipped {
        let glass = NSBezierPath()
        func at(_ x: CGFloat, _ y: CGFloat) -> NSPoint { NSPoint(x: x, y: y) }
        glass.move(to: at(22, 46))
        glass.curve(to: at(58, 106), controlPoint1: at(22, 84), controlPoint2: at(56, 92))
        glass.curve(to: at(22, 168), controlPoint1: at(56, 120), controlPoint2: at(22, 128))
        glass.line(to: at(102, 168))
        glass.curve(to: at(66, 106), controlPoint1: at(102, 128), controlPoint2: at(68, 120))
        glass.curve(to: at(102, 46), controlPoint1: at(68, 92), controlPoint2: at(102, 84))
        glass.close()
        NSColor(white: 1, alpha: 0.16).setFill()
        glass.fill()

        NSGraphicsContext.saveGraphicsState()
        glass.addClip()
        func pieces(from bottom: CGFloat, upTo level: CGFloat) {
            for r in 0..<11 {
                for i in 0..<14 {
                    let x = 20 + CGFloat(r % 2) * 3 + CGFloat(i) * 6.4, y = bottom - 3 - CGFloat(r) * 5.2
                    guard y > level + CGFloat((i * 7 + r * 3) % 9) / 2 - 2 else { continue }   // an uneven surface
                    NSGraphicsContext.saveGraphicsState()
                    let cg = NSGraphicsContext.current!.cgContext
                    cg.translateBy(x: x, y: y)
                    cg.rotate(by: (CGFloat(i) * 2.3 + CGFloat(r) * 1.7).truncatingRemainder(dividingBy: 3))
                    box(-3.4, -2.6, 6.8, 5.2, party[(i * 3 + r * 2) % 5])
                    NSGraphicsContext.restoreGraphicsState()
                }
            }
        }
        if p < 1 { pieces(from: 105, upTo: 50 + 54 * pow(p, 1.5)) }
        pieces(from: 168, upTo: confettiTop(p))
        NSGraphicsContext.restoreGraphicsState()

        NSGraphicsContext.saveGraphicsState()
        shadow.set()
        NSColor.white.setStroke()
        glass.lineWidth = 3
        glass.stroke()
        NSGraphicsContext.restoreGraphicsState()
        grouped(shadow) {
            poly([(46, 41), (62, 11), (78, 41)], rgb(1, 0.35, 0.51))
            dot(54, 34, 2.6, gold); dot(67, 35, 2.6, party[2]); dot(62, 24, 2.4, .white)
            dot(62, 10, 5, gold)
            for y: CGFloat in [45, 170] { limb(18, y, 106, y, 7, gold) }
        }
    }
}

/// A big hollow sheep that fills with a rainbow from the feet up, and smiles with closed eyes when full.
func drawRainbowSheep(_ p: CGFloat, shadow: NSShadow) {
    flipped {
        let body = NSBezierPath()
        for (x, y, r) in [(38, 92, 21), (64, 80, 23), (92, 90, 21), (104, 114, 20), (92, 138, 21), (64, 144, 22),
                          (36, 136, 21), (24, 114, 19), (64, 112, 36)] as [(CGFloat, CGFloat, CGFloat)] {
            body.appendOval(in: NSRect(x: x - r, y: y - r, width: 2 * r, height: 2 * r))
        }
        for x: CGFloat in [38, 80] { body.appendRect(NSRect(x: x, y: 150, width: 12, height: 22)) }
        body.lineJoinStyle = .round
        body.lineWidth = 7
        grouped(shadow) {   // only the outline
            NSColor.white.setStroke()
            body.stroke()
            let cg = NSGraphicsContext.current!.cgContext
            NSShadow().set()
            cg.setBlendMode(.destinationOut)
            NSColor.black.setFill()
            body.fill()
            cg.setBlendMode(.normal)
        }
        rgb(0.24, 0.20, 0.43, 0.55).setFill()
        body.fill()

        let top: CGFloat = 57, bottom: CGFloat = 172, level = bottom - (bottom - top) * p
        NSGraphicsContext.saveGraphicsState()
        body.addClip()
        let water = NSBezierPath()
        water.move(to: NSPoint(x: 0, y: bottom + 2))
        for x in stride(from: CGFloat(0), through: 140, by: 4) {
            water.line(to: NSPoint(x: x, y: level + (p > 0 && p < 1 ? sin(x * 0.13 + p * 60) * 1.8 : 0)))
        }
        water.line(to: NSPoint(x: 140, y: bottom + 2))
        water.addClip()
        NSGradient(colors: [party[0], rgb(1, 0.60, 0.35), gold, party[4], party[2], party[3]])!
            .draw(in: NSRect(x: 0, y: top, width: 140, height: bottom - top), angle: 90)
        NSGraphicsContext.restoreGraphicsState()

        let skin = rgb(1, 0.89, 0.81)
        for x: CGFloat in [33, 95] { dot(x, 92, 8, rgb(1, 0.79, 0.68), 5) }
        dot(64, 99, 23, skin, 20)
        dot(50, 80, 8, .white); dot(64, 76, 9, .white); dot(78, 80, 8, .white)
        for x: CGFloat in [55, 73] {
            if p >= 1 { arc(x, 99, 3.5, 180, 360, 2.2, ink) } else { dot(x, 97, 2.7, ink) }
        }
        for x: CGFloat in [49, 79] { dot(x, 105, 4, rgb(1, 0.62, 0.68), 3) }
        arc(64, 103, 4, 8, 172, 2.2, ink)
        dot(64, 124, 6, gold); dot(64, 126, 1.4, rgb(0.54, 0.35, 0.06))
    }
}

/// Position of the framed view in the sunrise theme, and of the sea in it.
let skyFrame = NSRect(x: 6, y: 36, width: 128, height: 166), seaFrame = NSRect(x: 6, y: 30, width: 128, height: 52)
let sunArea = NSRect(x: -30, y: -30, width: 60, height: 60), rayArea = NSRect(x: -60, y: -60, width: 120, height: 120)
/// Height of the middle of the sun: from just under the horizon to high in the sky.
func sunHeight(_ p: CGFloat) -> CGFloat { 68 + 88 * p }

func drawSky(_ p: CGFloat) {
    NSGradient(starting: mix(rgb(0.28, 0.20, 0.43), rgb(1, 0.84, 0.51), p), ending: mix(rgb(0.09, 0.09, 0.26), rgb(0.36, 0.75, 0.98), p))!
        .draw(in: NSRect(x: 0, y: 80, width: 140, height: 124), angle: 90)
    for (i, s) in [(16, 190), (38, 176), (27, 154), (58, 193), (74, 170), (96, 188), (112, 160), (124, 180), (52, 142), (92, 144), (18, 126), (120, 130)].enumerated() {
        dot(CGFloat(s.0), CGFloat(s.1), i % 3 == 0 ? 1.5 : 1, NSColor(white: 1, alpha: max(0, 0.9 - p * 1.7)))
    }
}
func drawRays(_ p: CGFloat) {
    for i in 0..<12 {
        let a = CGFloat(i) * .pi / 6, out = 46 + p * 12
        func to(_ r: CGFloat, _ side: CGFloat) -> (CGFloat, CGFloat) { (cos(a) * r - sin(a) * side, sin(a) * r + cos(a) * side) }
        poly([to(30, -5), to(out, 0), to(30, 5)], rgb(1, 0.90, 0.54, 0.25 + 0.45 * p), round: 0)
    }
}
func drawSun(_ p: CGFloat) {
    flipped(0) {
        let brown = rgb(0.48, 0.23, 0.06)
        dot(0, 0, 25, mix(rgb(1, 0.38, 0.27), rgb(1, 0.78, 0.20), p))
        for d: CGFloat in [-1, 1] { dot(d * 8, -2, 2.4, brown); dot(d * 14, 4, 3.4, rgb(1, 0.56, 0.48)) }
        arc(0, 2, 5, 8, 172, 1.8, brown)
    }
}
func drawSea(_ p: CGFloat) {
    box(0, 30, 140, 52, mix(rgb(0.15, 0.16, 0.36), rgb(0.25, 0.67, 0.86), p))
    for i in 0..<5 {
        let w = 36 - CGFloat(i) * 4 + (i % 2 == 0 ? 4 : 0)
        box(70 - w / 2, 74 - CGFloat(i) * 8, w, 2.6, mix(rgb(1, 0.51, 0.35), rgb(1, 0.91, 0.59), p).withAlphaComponent(0.75), radius: 1.3)
    }
}

let partySheepArea = NSRect(x: -27, y: -26, width: 52, height: 58)
/// A small sheep in a red scarf with a bell. `arm` turns the waving arm; the origin is the middle of the body.
func drawPartySheep(arm: CGFloat) {
    let wool = rgb(1, 0.98, 0.94), dark = rgb(0.29, 0.25, 0.28)
    flipped(0) {
        for x: CGFloat in [-7, 3] { box(x, 14, 4, 8, dark) }
        let x = -12 - cos(arm) * 8 + sin(arm) * 3, y = 2 - sin(arm) * 8 - cos(arm) * 3
        limb(-12, 2, x, y, 7, wool)
        dot(-12 - cos(arm) * 11 + sin(arm) * 4, 2 - sin(arm) * 11 - cos(arm) * 4, 3, dark)
        for (x, y, r) in [(-9, 4, 8), (9, 4, 8), (-7, 11, 7), (7, 11, 7), (0, 8, 11)] as [(CGFloat, CGFloat, CGFloat)] { dot(x, y, r, wool) }
        for d: CGFloat in [-1, 1] { dot(d * 14, -10, 4, rgb(0.94, 0.71, 0.60), 3) }
        for (x, y, r) in [(-8, -17, 6), (0, -20, 7), (8, -17, 6), (-11, -11, 5), (11, -11, 5)] as [(CGFloat, CGFloat, CGFloat)] { dot(x, y, r, wool) }
        dot(0, -9, 10, rgb(1, 0.89, 0.81), 9)
        for d: CGFloat in [-1, 1] { dot(d * 4, -10, 1.5, ink); dot(d * 7, -6, 2, rgb(1, 0.62, 0.68)) }
        arc(0, -7, 2.2, 12, 168, 1, ink)
        box(-9, -1, 18, 4, rgb(0.91, 0.25, 0.31), radius: 1); dot(0, 2, 2.6, gold)
    }
}

let burstArea = NSRect(x: -20, y: -20, width: 40, height: 40)
/// Where fireworks go off when the time is up: x, y and radius.
let bursts: [(x: CGFloat, y: CGFloat, r: CGFloat)] = [(24, 184, 19), (116, 180, 18), (70, 191, 15), (15, 138, 13), (126, 132, 13)]
func drawBurst(_ c: NSColor) {
    for i in 0..<12 {
        let a = CGFloat(i) * .pi / 6
        limb(cos(a) * 10, sin(a) * 10, cos(a) * 18, sin(a) * 18, 1.8, c)
        dot(cos(a + 0.26) * 14, sin(a + 0.26) * 14, 1.1, .white)
    }
}
