# 7일의 거리 — Dating Sim (Unity MVP 스켈레톤)

Unity **6000.5.10f1** 기준. 모바일 세로(1080×1920) + WebGL 배포 전제.

---

## 처음 한 번만: 5분 셋업

### 1) 프로젝트 열기
Unity Hub → **Add** → `dating-game/DatingSim` 폴더 선택 → 열기.
(첫 실행은 Library 폴더를 만드느라 몇 분 걸립니다.)

### 2) TextMeshPro 리소스 설치
메뉴 → **Window ▸ TextMeshPro ▸ Import TMP Essential Resources** → Import.
대사에 한글이 들어가므로 이 단계는 필수입니다.

### 3) 한글 폰트 만들기 (한글이 □□□ 로 보이면 이것 때문)
1. 한글 폰트 `.ttf` 를 `Assets/Art/Fonts/` 에 넣습니다. (Noto Sans KR 추천 — 아래 "필요한 소스" 참고)
2. 메뉴 → **Window ▸ TextMeshPro ▸ Font Asset Creator**
3. Source Font File = 넣은 ttf
   - Sampling Point Size: `Auto Sizing`
   - Atlas Resolution: `2048 × 2048`
   - Character Set: `Unicode Range (Hex)`
   - Character Sequence 에 붙여넣기:
     ```
     20-7E,AC00-D7A3,3131-318E,2010-2027,3000-303F,FF01-FF60
     ```
4. **Generate Font Atlas → Save** (`Assets/Art/Fonts/NotoSansKR SDF.asset`)
5. 메뉴 → **Edit ▸ Project Settings ▸ TextMesh Pro ▸ Settings** →
   `Default Font Asset` 을 방금 만든 SDF 애셋으로 지정.

### 4) 스켈레톤 생성
메뉴 → **Tools ▸ DatingSim ▸ Build Project Skeleton**
→ 캐릭터 애셋 3개 + `Boot / Title / Main / Ending` 씬 4개가 만들어지고 Build Settings에 등록됩니다.

### 5) 캐릭터 이미지 연결
메뉴 → **Tools ▸ DatingSim ▸ Import Character Sprites**
→ `Assets/Art/Characters/MaleXX/` 안의 `male01_smile.png` 같은 파일을 Sprite로 임포트하고
   CharacterData의 표정 슬롯에 자동으로 꽂아줍니다.

### 6) 실행
`Assets/Scenes/Boot.unity` 를 열고 **Play**.
Game 뷰 해상도는 상단 드롭다운에서 **1080×1920 (Portrait)** 로 맞추세요.

---

## 지금 동작하는 것

```
Boot → Title(이름 입력) → Main(캐릭터 선택 → 대화 → 선택지 → 관계 변화 → 하루 종료) → Day 7 후 Ending
```

- 선택지가 호감도/신뢰도를 바꾸고, 그 수치가 **다음 대사를 바꿉니다** (`variants`)
- 플래그로 캐릭터가 과거를 기억합니다 (`likesCoffee`, `sharedUmbrella` …)
- 세이브/로드 (에디터는 파일, WebGL은 PlayerPrefs 자동 전환)
- 엔딩은 관계 수치에 따라 Normal / Romance 분기

**수치는 화면에 숫자로 보여주지 않습니다.** 카드의 문구("조금 신경 쓰이는 사이")와 대사 변화로만 체감시킵니다. (PRD §24)

---

## 폴더 구조

```
Assets/
├── Art/Characters/Male01~03/    캐릭터 이미지  ← 여기에 이미지를 넣는다
├── Art/Backgrounds/             배경 (Resources/Backgrounds 로도 로드 가능)
├── Data/Characters/             CharacterData 애셋 (자동 생성)
├── Editor/                      셋업 툴 (게임에 포함되지 않음)
├── Resources/Data/              ★ 대사·이벤트 JSON — 스토리 작업은 전부 여기서
│   ├── events.json
│   ├── dialogue_male01.json
│   ├── dialogue_male02.json
│   └── dialogue_male03.json
├── Scenes/                      Boot / Title / Main / Ending
└── Scripts/
    ├── Core/       GameManager, GameState, GameConfig, Bootstrap
    ├── Character/  CharacterData(SO), CharacterState, RelationshipStage
    ├── Dialogue/   DialogueData, DialogueDatabase, DialogueRunner
    ├── Events/     EventData, EventManager
    ├── Save/       SaveManager
    └── UI/         DialogueView, MainSceneController, TitleView, EndingView, ChoiceButtonView
```

---

## 대사 추가하는 법 (코드 안 건드림)

`Assets/Resources/Data/dialogue_male01.json` 의 `nodes` 배열에 추가:

```json
{
  "id": "male01_d4_01",
  "speaker": "male01",
  "expression": "smile",
  "background": "cafe",
  "text": "오늘 시간 괜찮아요?",
  "variants": [
    { "minAffection": 15, "requiredFlag": "sharedUmbrella",
      "text": "저번에 우산 같이 썼던 날, 감기 안 걸렸죠?" }
  ],
  "choices": [
    { "text": "괜찮아요.", "affection": 2, "trust": 2, "next": "male01_d4_a" },
    { "text": "왜 물어봐요?", "affection": 3, "trust": 0,
      "setFlags": ["teasedMale01"], "next": "male01_d4_b" }
  ]
}
```

그리고 `events.json` 에 진입점을 등록:

```json
{ "id": "male01_d4", "characterId": "male01", "startNode": "male01_d4_01",
  "minDay": 4, "maxDay": 99, "minAffection": 10, "minTrust": 0, "minStage": 2,
  "requiredFlags": [], "forbiddenFlags": [], "repeatable": false }
```

- `speaker`: 캐릭터 id / `"player"` / `"narration"`
- `next` 가 비어 있으면 그 노드에서 이벤트가 끝납니다
- `{player}` 는 플레이어 이름으로 치환됩니다
- `variants` 는 조건을 만족하는 것 중 **가장 조건이 높은 것**이 이깁니다

---

## WebGL 빌드

File ▸ Build Settings ▸ Platform = **WebGL** ▸ Switch Platform ▸ Build.
Player Settings에서 Resolution을 세로 비율로 맞추면 모바일 브라우저에서 자연스럽습니다.
