import AppKit

/// The twelve zodiac animals, plus the cat. Santa belongs to the Christmas theme and isn't in the menu.
let petNames: [(id: String, name: String)] = [
    ("rat", L("Rat", "쥐")), ("ox", L("Ox", "소")), ("tiger", L("Tiger", "호랑이")), ("rabbit", L("Rabbit", "토끼")),
    ("dragon", L("Dragon", "용")), ("snake", L("Snake", "뱀")), ("horse", L("Horse", "말")), ("sheep", L("Sheep", "양")),
    ("monkey", L("Monkey", "원숭이")), ("rooster", L("Rooster", "닭")), ("dog", L("Dog", "강아지")), ("pig", L("Pig", "돼지")),
    ("cat", L("Cat", "고양이")),
]
let petArea = NSRect(x: -30, y: -5, width: 60, height: 68)

private let furs: [String: (NSColor, NSColor)] = [
    "rat": (rgb(0.76, 0.77, 0.83), rgb(0.60, 0.61, 0.70)),
    "ox": (rgb(0.76, 0.55, 0.40), rgb(0.55, 0.37, 0.26)),
    "tiger": (rgb(1.00, 0.70, 0.32), rgb(0.33, 0.22, 0.18)),
    "rabbit": (rgb(1.00, 0.97, 0.96), rgb(0.95, 0.88, 0.88)),
    "dragon": (rgb(0.48, 0.80, 0.62), rgb(0.25, 0.60, 0.48)),
    "snake": (rgb(0.66, 0.84, 0.42), rgb(0.44, 0.66, 0.27)),
    "horse": (rgb(0.80, 0.56, 0.37), rgb(0.40, 0.25, 0.18)),
    "sheep": (rgb(1.00, 0.98, 0.94), rgb(0.86, 0.72, 0.58)),
    "monkey": (rgb(0.66, 0.45, 0.32), rgb(0.50, 0.33, 0.23)),
    "rooster": (rgb(1.00, 0.97, 0.90), rgb(0.20, 0.45, 0.42)),
    "dog": (rgb(0.98, 0.93, 0.85), rgb(0.72, 0.50, 0.34)),
    "pig": (rgb(1.00, 0.76, 0.80), rgb(0.95, 0.56, 0.65)),
    "cat": (rgb(1.00, 0.77, 0.48), rgb(0.93, 0.56, 0.27)),
    "santa": (rgb(0.86, 0.18, 0.20), rgb(0.66, 0.10, 0.14)),
]

/// Sits facing the viewer; the origin is the bottom center. `arm` is the waving arm's angle in radians.
func drawPet(_ id: String, arm: CGFloat) {
    let (fur, dark) = furs[id] ?? furs["dog"]!
    let pinkSkin = rgb(1, 0.62, 0.70), cream = rgb(1, 0.93, 0.84), gold = rgb(0.98, 0.80, 0.36), white = NSColor.white
    let ax = cos(arm) * 13, ay = sin(arm) * 13

    if id == "snake" {
        limb(12, 5, 14 + ax * 0.8, 6 + ay * 0.8, 5, fur)   // the tail tip waves instead of an arm
        oval(-19, -1, 36, 13, dark); oval(-18, 0, 34, 12, fur)
        oval(-14, 8, 27, 12, dark); oval(-13, 9, 25, 11, fur)
        limb(-1, 15, 0, 24, 11, fur)
    } else {
        // Tail
        switch id {
        case "rat": limb(9, 4, 19, 6, 2.2, pinkSkin); limb(19, 6, 23, 12, 2.2, pinkSkin)
        case "rooster":
            for (x, y) in [(23, 12), (22, 18), (18, 23)] as [(CGFloat, CGFloat)] { limb(8, 8, x, y, 5, dark) }
        case "rabbit", "sheep": oval(9, 2, 10, 10, fur)
        case "tiger": limb(10, 5, 20, 10, 5, fur); limb(18, 9, 20, 10, 5, dark)
        case "dragon": poly([(8, 2), (24, 8), (9, 10)], fur); poly([(21, 4), (27, 10), (19, 11)], gold)
        case "horse": limb(10, 6, 19, 8, 6, dark); limb(19, 8, 20, 2, 5, dark)
        case "pig": limb(11, 6, 16, 9, 2.5, dark); limb(16, 9, 14, 12, 2.5, dark)
        case "santa": break
        default: limb(10, 5, 19, 10, 5, dark)
        }
        // Body
        if id == "sheep" { for (x, y) in [(-15, 4), (-15, 12), (4, 4), (4, 12)] as [(CGFloat, CGFloat)] { oval(x, y, 11, 11, fur) } }
        oval(-12, 0, 24, 27, fur)
        if id == "santa" {
            box(-3, 1, 6, 20, white, radius: 3)
            box(-12, 8, 24, 4, ink)
            box(-3, 7, 6, 6, gold, radius: 1)
        } else {
            oval(-6, 4, 12, 15, id == "dragon" ? rgb(1, 0.92, 0.62) : NSColor(white: 1, alpha: 0.6))
        }
        let feet: NSColor
        switch id {
        case "santa": feet = ink
        case "rooster": feet = rgb(0.98, 0.65, 0.25)
        case "ox", "horse", "sheep": feet = dark
        default: feet = fur
        }
        ovals(2, -1, 11, 7, feet)
    }

    // Ears and horns behind the head
    switch id {
    case "rat": ovals(5, 34, 15, 15, dark); ovals(8, 37, 9, 9, pinkSkin)
    case "ox": ovals(12, 30, 11, 7, dark); polys([(5, 40), (14, 50), (13, 38)], cream)
    case "tiger": ovals(4, 35, 11, 11, fur); ovals(6.5, 37.5, 6, 6, dark)
    case "rabbit": ovals(2.5, 36, 9, 24, fur); ovals(4.7, 39, 4.6, 17, pinkSkin)
    case "dragon":
        for s: CGFloat in [-1, 1] { limb(s * 7, 40, s * 11, 52, 3, gold); limb(s * 9, 46, s * 15, 49, 2.5, gold) }
        polys([(12, 24), (21, 30), (13, 35)], dark)
    case "horse": polys([(5, 40), (10, 50), (13, 38)], fur); oval(-6, 38, 12, 11, dark)
    case "monkey": ovals(11, 24, 11, 12, fur); ovals(13.5, 26.5, 6, 7, cream)
    case "rooster":
        for (x, y) in [(-9, 39), (-3.5, 41), (2, 39)] as [(CGFloat, CGFloat)] { oval(x, y, 7.5, 9, rgb(0.92, 0.25, 0.25)) }
    case "pig": polys([(4, 40), (13, 47), (14, 34)], dark)
    case "cat": polys([(4, 40), (12, 46), (13, 34)], dark)
    case "sheep":
        for i in 0..<9 {
            let a = CGFloat(i) / 9 * 2 * .pi
            oval(cos(a) * 13 - 6, 31 + sin(a) * 11 - 6, 12, 12, fur)
        }
    default: break
    }

    // Head
    let skin = rgb(1, 0.85, 0.74)
    if id == "sheep" { oval(-12, 18, 24, 23, cream); ovals(10, 25, 10, 6, dark); oval(-7, 36, 14, 9, fur) }
    else { oval(-15, 18, 30, 25, id == "santa" ? skin : fur) }

    // Markings
    switch id {
    case "dog": ovals(10, 20, 9, 19, dark)
    case "tiger":
        limb(0, 41, 0, 36, 2, dark); limb(-4.5, 40.5, -3.5, 37, 2, dark); limb(4.5, 40.5, 3.5, 37, 2, dark)
        for s: CGFloat in [-1, 1] { limb(s * 14, 33, s * 11, 32, 2, dark) }
        oval(-6, 20, 12, 8, white)
    case "cat":
        for x: CGFloat in [-3.5, 0, 3.5] { limb(x, 41, x, 38, 1.8, dark) }
    case "ox": oval(-10, 18, 20, 11, cream)
    case "horse": oval(-9, 17, 18, 12, cream); poly([(-5, 43), (6, 43), (-1, 35)], dark)
    case "monkey": ovals(0, 25, 11, 12, cream); oval(-10, 19, 20, 12, cream)
    case "dragon": polys([(0, 41), (3, 45), (6, 40)], gold); oval(-8, 19, 16, 9, rgb(0.70, 0.92, 0.76))
    case "santa":
        oval(-14, 10, 28, 18, white); ovals(5, 18, 11, 12, white)
        poly([(-13, 38), (13, 38), (8, 50), (15, 53), (0, 56)], fur)
        box(-16, 35, 32, 7, white, radius: 3.5)
        oval(12, 48, 9, 9, white)
    default: break
    }

    // Face
    ovals(4, 28, 4, 5, ink)
    ovals(6.5, 23.5, 5, 3, rgb(1, 0.50, 0.58, 0.75))
    switch id {
    case "pig":
        oval(-6, 21, 12, 8.5, dark); ovals(1.2, 23.4, 2.2, 3.6, rgb(0.72, 0.32, 0.42))
    case "ox", "horse", "dragon": ovals(2, 23.5, 2.4, 2.4, dark)
    case "rooster":
        ovals(0, 17.5, 4.5, 7, rgb(0.92, 0.25, 0.25)); poly([(-4, 27.5), (4, 27.5), (0, 21.5)], rgb(0.98, 0.70, 0.25))
    case "snake":
        limb(0, 21, 0, 16.5, 1.3, rgb(0.90, 0.25, 0.32)); limb(0, 17, -2, 15, 1.3, rgb(0.90, 0.25, 0.32)); limb(0, 17, 2, 15, 1.3, rgb(0.90, 0.25, 0.32))
        limb(-3, 23, 3, 23, 1.2, dark)
    case "santa": oval(-2.8, 24, 5.6, 4.6, rgb(0.96, 0.58, 0.52)); ovals(0, 21, 7, 3.6, rgb(0.93, 0.93, 0.95))
    case "dog", "tiger", "monkey": oval(-2.2, 25, 4.4, 3.2, ink)
    default: oval(-2.2, 25, 4.4, 3.2, rgb(0.95, 0.42, 0.52))
    }

    // Arms: one rests on the hourglass, the other waves
    if id != "snake" {
        let wide: CGFloat = id == "rooster" ? 8 : 6
        limb(-9, 14, -19, 18, wide, fur)
        limb(9, 14, 9 + ax, 14 + ay, wide, fur)
        if id == "santa" { oval(-23, 15, 7, 7, white); oval(5.5 + ax, 10.5 + ay, 7, 7, white) }
        if id == "ox" || id == "horse" { oval(6.2 + ax, 11.2 + ay, 5.6, 5.6, dark) }
    }
}

let craneArea = NSRect(x: -31, y: -25, width: 68, height: 52)

/// A red-crowned crane flying right; `flap` runs from -1 (wings down) to 1 (wings up).
func drawCrane(flap: CGFloat) {
    let black = rgb(0.16, 0.15, 0.20)
    func wing(_ dx: CGFloat, _ c: NSColor) {
        let front = (6 + dx, CGFloat(2)), back = (-9 + dx, CGFloat(1)), tip = (-5 + dx, 2 + flap * 21)
        func to(_ p: (CGFloat, CGFloat), _ t: CGFloat) -> (CGFloat, CGFloat) { (p.0 + (tip.0 - p.0) * t, p.1 + (tip.1 - p.1) * t) }
        poly([front, tip, back], c, round: 2)
        poly([to(front, 0.62), tip, to(back, 0.45)], black, round: 2)
    }
    limb(-11, -1, -28, -4, 1.2, black); limb(-11, 0, -28, -2, 1.2, black)
    wing(5, rgb(0.86, 0.87, 0.93))
    oval(-17, -4, 11, 6, black)
    oval(-13, -5, 24, 10, .white)
    limb(9, 1, 21, 7, 3.2, black)
    limb(24, 8, 33, 7, 1.6, rgb(0.78, 0.70, 0.45))
    oval(19, 5, 7.5, 6.5, .white)
    oval(20, 9, 5, 3, rgb(0.90, 0.16, 0.18))
    wing(0, .white)
}
