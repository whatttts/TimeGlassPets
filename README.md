# TimeGlassPets 🐶⏳

A tiny hourglass that floats on your screen, on Mac and Windows, with an animal friend that waves at you while you focus.

![TimeGlassPets](docs/screenshot.png)

- **Hourglass:** six sand colors, and thirteen animals: the twelve zodiac animals and a cat
- **Christmas:** snow falls, Santa waves, and the green drains out of the tree as time passes, lighting up the ornaments
- **New Year:** three themes that fill up as time passes and end in fireworks: the first sunrise of the year, an hourglass full of confetti, and a big sheep that fills with a rainbow
- Small, see-through, and always on top, on every Space
- 15 minutes to 2 hours from the menu, or type any time up to 10 hours
- Plays a sound when time is up
- Any size you like
- Remembers its time, place, size, and look
- Light: under 1% CPU at the default size, and under 2% at the largest
- No network access, no tracking

![Animals and sand colors](docs/animals.png)

## Install

### Mac

Needs macOS 11 or later, on Apple Silicon or Intel.

**With Terminal:** paste this line. It downloads the latest version, puts it in Applications, and opens it. To update, quit the app and run it again.

```
curl -fL https://github.com/whatttts/TimeGlassPets/releases/latest/download/TimeGlassPets.zip -o /tmp/TimeGlassPets.zip && ditto -x -k /tmp/TimeGlassPets.zip /Applications && open /Applications/TimeGlassPets.app
```

**By hand:**

1. Download `TimeGlassPets.zip` from the [latest release](https://github.com/whatttts/TimeGlassPets/releases/latest) and unzip it.
2. Move `TimeGlassPets.app` to Applications and open it.
3. The app isn't notarized by Apple, so macOS blocks it the first time. Go to **System Settings → Privacy & Security** and click **Open Anyway**. On older macOS versions, right-click the app and choose **Open**.

### Windows

Needs Windows 10 (version 1903 or later) or Windows 11. There is nothing to install.

1. Download [TimeGlassPets.exe](https://github.com/whatttts/TimeGlassPets/releases/latest/download/TimeGlassPets.exe) and put it wherever you like.
2. Double-click it. The app isn't signed, so Windows may show "Windows protected your PC" the first time. Click **More info**, then **Run anyway**.

To remove it, quit the app and delete the file. Settings are kept in the registry under `HKEY_CURRENT_USER\Software\TimeGlassPets`.

## Use

| Action | What it does |
|---|---|
| Drag | Move it |
| Drag a corner | Resize it |
| Double-click | Pause or resume |
| Right-click | Change the time, theme, size, sand color, or animal; restart; quit |

## Build

Mac, with the Xcode Command Line Tools installed:

```
./build.sh
```

Windows, with the .NET SDK installed:

```
dotnet build Windows/TimeGlassPets.csproj -c Release -o out/app
```

---

## 한국어

Mac과 Windows 화면 위에 떠 있는 작은 모래시계입니다. 집중하는 동안 동물 친구가 옆에서 손을 흔들어 줍니다.

- **모래시계:** 모래 색 6가지, 12간지 동물과 고양이
- **크리스마스:** 눈이 내리고 산타가 손을 흔들며, 시간이 지날수록 트리의 초록 잎이 줄어들고 전구가 켜집니다
- **새해:** 시간이 갈수록 차오르고 불꽃놀이로 끝나는 테마 3가지입니다. 새해 첫 해돋이, 색종이 모래시계, 무지개색으로 차오르는 큰 양

**Mac에 설치** (macOS 11 이상)

**터미널로 설치:** 아래 한 줄을 붙여넣으면 최신 버전을 받아 응용 프로그램 폴더에 넣고 실행합니다. 업데이트할 때는 앱을 종료하고 다시 실행하세요.

```
curl -fL https://github.com/whatttts/TimeGlassPets/releases/latest/download/TimeGlassPets.zip -o /tmp/TimeGlassPets.zip && ditto -x -k /tmp/TimeGlassPets.zip /Applications && open /Applications/TimeGlassPets.app
```

**직접 설치:**

1. [최신 릴리스](https://github.com/whatttts/TimeGlassPets/releases/latest)에서 `TimeGlassPets.zip`을 받아 압축을 풉니다.
2. `TimeGlassPets.app`을 응용 프로그램 폴더로 옮기고 엽니다.
3. Apple 공증을 받지 않은 앱이라 처음에는 차단됩니다. **시스템 설정 → 개인정보 보호 및 보안**에서 **그래도 열기**를 눌러주세요. 이전 버전의 macOS에서는 앱을 우클릭하고 **열기**를 고르면 됩니다.

**Windows에서 쓰기** (Windows 10 버전 1903 이상, Windows 11)

1. [TimeGlassPets.exe](https://github.com/whatttts/TimeGlassPets/releases/latest/download/TimeGlassPets.exe)를 받아 원하는 곳에 둡니다. 설치 과정은 없습니다.
2. 더블클릭해서 엽니다. 서명이 없는 앱이라 처음에 "Windows의 PC 보호" 창이 나올 수 있습니다. **추가 정보**를 누르고 **실행**을 누르세요.

**사용법:** 드래그로 이동, 모서리를 끌어 크기 조절, 더블클릭으로 일시정지/재개, 우클릭으로 시간(직접 입력 가능)·테마·크기·모래 색·동물 변경, 다시 시작, 종료

## License

[MIT](LICENSE)
