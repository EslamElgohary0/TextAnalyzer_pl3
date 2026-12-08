
module Theme

open System.Drawing

let rgb r g b = Color.FromArgb(r, g, b)

let paper = rgb 243 237 226
let card = rgb 251 248 241
let ink = rgb 38 50 58
let cream = rgb 250 244 232
let terracotta = rgb 200 85 61
let sage = rgb 88 139 139
let mustard = rgb 233 180 76
let mustardDark = rgb 176 122 16
let borderCol = rgb 217 207 188
let muted = rgb 125 128 130
let palette = [| terracotta; sage; mustard; ink |]

let inkBrush = new SolidBrush(ink)
let mutedBrush = new SolidBrush(muted)

let font (name: string) (size: float32) (style: FontStyle) = new Font(name, size, style)
let fTitle = font "Georgia" 24.0f (FontStyle.Bold ||| FontStyle.Italic)
let fCap = font "Segoe UI Semibold" 9.0f FontStyle.Regular
let fBody = font "Segoe UI" 10.0f FontStyle.Regular
let fInput = font "Georgia" 13.0f FontStyle.Regular
let fBig = font "Georgia" 26.0f FontStyle.Bold
let fLevel = font "Georgia" 20.0f (FontStyle.Bold ||| FontStyle.Italic)
let fBtn = font "Segoe UI Semibold" 10.0f FontStyle.Regular
let fEmpty = font "Georgia" 11.0f FontStyle.Italic