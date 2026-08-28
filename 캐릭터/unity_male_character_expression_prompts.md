# Unity 연애 시뮬레이션 — 남성 캐릭터 표정 스프라이트 프롬프트

> 조합식 프롬프트다. 최종 프롬프트 = **[A 공통 LOCK] + [B 캐릭터 IDENTITY] + [C 표정 델타]**
> 세 블록을 순서대로 이어 붙여서 한 번에 입력한다.
> 블록을 나눈 이유: 표정마다 identity lock을 통째로 반복하면 프롬프트가 길어져
> 정작 중요한 "표정 델타"에 모델이 집중하지 못한다.

---

## 0. 출력 규격 (전 캐릭터 공통, 협상 불가)

```text
캔버스      1024 × 1536 px  (세로 3:2)
포맷        PNG + 알파 (투명 배경)
구도        허리 위 상반신 / 정면 / 시선은 카메라
머리 상단   캔버스 위에서 6~10% 지점
눈높이      캔버스 위에서 약 30% 지점
어깨 폭     캔버스 가로의 75~90%
하단        허리 언저리에서 자연스럽게 끝남 (잘린 티가 나도 무방)
```

**세 캐릭터가 같은 규격을 공유해야 한다.** 게임에서 캐릭터를 바꿀 때마다
머리 크기와 위치가 튀면 그 자체로 싸구려로 보인다. 표정 다양성보다 이게 먼저다.

파일명은 반드시 아래 형식을 지킨다. 이 이름으로 Unity가 자동 인식한다.

```text
{캐릭터id}_{표정키}.png     예) male01_smile.png
```

---

## 0-B. 표정 키 — 4종으로 통일

**캐릭터마다 표정 이름을 다르게 두지 않는다.** 대사 데이터에서
`"expression": "smile"` 한 줄로 세 캐릭터 모두를 쓸 수 있어야 한다.
같은 키라도 캐릭터마다 강도와 성격이 다른 것이 이 게임의 재미다.

| 키 | 우주 (male01) | 민석 (male02) | 하준 (male03) |
|---|---|---|---|
| `neutral` | 편안한 무표정 | 읽히지 않는 무표정 | 차분한 경청 |
| `smile` | 활짝 웃음 (치아 보임) | 한쪽 입꼬리만 | 옅은 미소 (입 다묾) |
| `close` | 수줍음 / 들킨 얼굴 | **제대로 된 웃음** (희귀) | 표정 관리가 무너지는 순간 |
| `serious` | 걱정 | 갑자기 진지해짐 | 조용히 진지함 |

`close`는 **관계가 깊어졌을 때만 나오는 얼굴**이다. 초반에는 절대 안 쓴다.
이 한 장이 각 캐릭터의 보상이고, 스크린샷으로 공유되는 그림도 이거다.

우선순위가 급하면 **`neutral` → `smile` → `close` → `serious`** 순서로 만든다.
`serious`는 없어도 게임이 돌아간다.

> 4종을 다 못 채워도 된다. 비어 있는 키는 Unity 임포터가 자동으로
> 다른 표정으로 대체하므로 화면이 깨지지 않는다.

---

## 0-C. 지금 먼저 해결할 것

### ① 하준(male03) MASTER를 다시 뽑아야 한다

현재 master는 **책상에 팔을 얹은 자세**인데 누끼로 책상을 지우면서
팔이 허공에 뜬 상태가 됐다. 배경 위에 올리면 허공에 기대고 있는 그림이 된다.

→ **책상 없이, 팔을 자연스럽게 내린 상반신**으로 master부터 다시 만든다.
전완근과 손목시계는 캐릭터의 핵심 매력이므로 걷어올린 소매와
팔뚝이 보이는 구도는 유지한다.

### ② 세 캐릭터의 크롭 기준이 서로 다르다

```text
우주   가슴 위 바스트샷      ← 제일 확대됨
민석   허벅지까지 3/4 전신   ← 제일 축소됨
하준   책상에 기댄 미드샷
```

→ 0번 출력 규격으로 **master 3장을 먼저 통일한 뒤** 표정 파생을 시작한다.
표정을 다 만든 뒤에 규격을 바꾸면 전부 다시 만들어야 한다.

### ③ MASTER 확정

표정은 **항상 master에서 직접 파생**한다.
이전에 생성한 표정 이미지를 다음 표정의 레퍼런스로 쓰면
세대를 거칠수록 얼굴이 조금씩 밀린다.

```text
male01_master.png
male02_master.png
male03_master.png
```

---

# A. 공통 LOCK 블록

> 모든 표정 프롬프트 맨 앞에 그대로 붙인다. 수정하지 않는다.

```text
Use the provided reference image as the MASTER SPRITE
and the definitive identity reference.

This is a LOCALIZED FACIAL EXPRESSION EDIT of an existing
game character sprite. It is NOT a new portrait.
Everything except the face must come out pixel-identical.

==============================
CANVAS / SCALE / POSE LOCK
==============================

Keep EXACTLY the same:
- pixel dimensions and aspect ratio
- character scale, head size, face size
- the canvas coordinates of the top of the hair, the eyes,
  the chin, and both shoulders
- shoulder width, torso position, arm positions
- body angle, camera angle, camera distance, focal length, perspective

Do NOT crop, zoom, resize, recenter, reframe, or move the character.

==============================
FRAMING LOCK
==============================

Keep the head, the FULL width of both shoulders, the upper torso,
and a clearly visible portion of both arms inside the frame.

Do NOT convert this into a face-only portrait or a tight headshot.
Do NOT crop the shoulders or arms.

==============================
POSE LOCK
==============================

Shoulders, torso, arms, hands and neck remain completely unchanged.
Only the micro-movements that naturally accompany the requested
facial expression are permitted.

==============================
OUTPUT
==============================

Fully transparent alpha background.
Preserve fine individual hair strands cleanly at the edges.
No colour fringing or halo around the silhouette.
Unity-ready transparent PNG at the same exact canvas dimensions.
```

---

# B. 캐릭터별 IDENTITY 블록

> A 바로 뒤에 붙인다. 캐릭터마다 한 번 정해두고 계속 재사용한다.

## B-1. 우주 (male01) — 따뜻한 강아지상

```text
==============================
IDENTITY LOCK — DO NOT ALTER
==============================

Preserve exactly the same person:
- facial structure and proportions
- large eyes with subtle inner double eyelids
- eye spacing, eyebrows, nose, lips, mouth width
- soft downturned outer eye corners
- jawline, cheekbones, ears
- skin tone and natural skin texture
- hairstyle, hairline and hair volume
- apparent age (late twenties)
- neck thickness, broad shoulders, chest and arm proportions
- muscular, sturdy athletic build
- clothing

The contrast between his soft friendly face and his solid
masculine build is the core of this character. Preserve both.

Do not beautify, redesign, slim, bulk up, age or reinterpret him.
Do not add features that are absent from the master image.
```

## B-2. 민석 (male02) — 날카로운 모델상

```text
==============================
IDENTITY LOCK — DO NOT ALTER
==============================

Preserve exactly the same person:
- natural monolid eye anatomy — NEVER add double eyelids
- long, sharply cut eye shape, eye spacing, eyebrows
- nose, lips and natural mouth width
- prominent cheekbones, lean facial structure with low facial fat
- sharply defined jawline
- skin tone and texture
- hairstyle, hairline and hair volume
- apparent age (early thirties)
- neck proportions, shoulder width
- slim but toned physique, long limbs, model-like proportions
- clothing

Never round or soften his facial structure.
Never change his body type.
Do not add features that are absent from the master image.
```

## B-3. 하준 (male03) — 지적인 인상 / 안경

```text
==============================
IDENTITY LOCK — DO NOT ALTER
==============================

Preserve exactly the same person:
- natural monolid eye anatomy — NEVER add double eyelids
- straight eyebrows, defined nose bridge
- eye size and spacing, lips, jawline, cheekbones
- skin tone and texture
- hairstyle and hairline
- apparent age (early thirties)
- broad shoulders, chest and torso proportions, muscularity
- strong forearms and hands
- rolled-up shirt sleeves, shirt, wristwatch

GLASSES LOCK:
Thin rectangular black glasses.
Keep the frame shape, thickness, width, and its exact position
on his nose and ears identical to the master image.
Do not restyle, resize, tint, or remove the glasses.
Do not add reflections or glare that were not in the master.

His forearms and hands are signature features of this character
and must remain clearly visible and unchanged.

Do not add features that are absent from the master image.
```

---

# C. 표정 델타 블록

> A + B 뒤에 붙인다. 여기만 표정마다 바뀐다.
> 짧게 유지하는 것이 중요하다. 길수록 모델이 얼굴 외의 것을 건드린다.

---

## 우주 (male01)

### C-1-1. `male01_neutral`

```text
==============================
EXPRESSION — RELAXED AND OPEN
==============================

Give him a relaxed, naturally approachable resting expression.

His lips are gently closed. There is only the faintest natural warmth
at the corners of his mouth — he is NOT actively smiling.

His large eyes look directly into the camera lens.
The camera represents the eyes of the woman standing in front of him.
His gaze is open, comfortable and genuinely attentive.

It should read as: "I'm comfortable around you."

He looks warm even without smiling.
NOT blank. NOT cold. NOT stern. NOT a professional headshot pose.
```

### C-1-2. `male01_smile` — 핵심 호감 표정

```text
==============================
EXPRESSION — GENUINE BRIGHT SMILE
==============================

The woman in front of him has just said something that genuinely
made him happy, and it shows immediately.

Give him a broad, spontaneous, unguarded smile.
His upper teeth are naturally visible.
Both mouth corners rise clearly and his cheeks lift noticeably.
Because his cheeks rise, his large eyes narrow slightly into a
genuine warm eye-smile.

His eyes stay locked directly on the viewer.

It should read as: "I really like being with you."

NOT a polite smile. NOT a commercial smile. NOT posed.
NOT exaggerated laughter.

MICRO-ACTION: his chin lowers an almost imperceptible amount
as the smile breaks through. Head and body position unchanged.
```

### C-1-3. `male01_close` — 수줍음 / 들킨 얼굴

```text
==============================
EXPRESSION — CAUGHT OFF GUARD
==============================

The woman in front of him has just given him a surprisingly direct
romantic compliment. His usual easy friendliness briefly breaks.

He tries to keep his face normal, but a small involuntary smile escapes.

His lips stay closed.
The corners of his mouth rise unevenly and softly, as if he is
trying not to grin. His cheeks lift slightly.
His eyebrows lift very subtly in genuine surprise.
His eyes shift a tiny amount away from perfect eye contact,
then drift back toward the viewer.

He looks pleased, slightly bashful, and genuinely affected.

He is still a confident adult man — the viewer simply caught him
off guard.

NOT exaggerated embarrassment. NO anime-style blushing.
NOT childish.

MICRO-ACTION: an extremely subtle downward tilt of the chin,
as if he instinctively glances down for half a second while
suppressing the smile. Shoulders, torso and arms unchanged.
```

### C-1-4. `male01_serious` — 걱정

```text
==============================
EXPRESSION — GENUINELY CONCERNED
==============================

Remove every trace of his usual smile. His lips close naturally.

His eyebrows draw together slightly.
His large friendly eyes become noticeably more focused
while staying emotionally warm.
He holds strong direct eye contact with the viewer.

Something the viewer just said has genuinely worried him.

It should read as: "Are you actually okay?"

The contrast against his bright smile must be obvious.
He should suddenly look more mature and protective.

NOT angry. NOT aggressive. NOT cold. NOT threatening.

MICRO-ACTION: his jaw sets slightly firmer and his chin raises
an almost imperceptible amount. Shoulders, torso and arms unchanged.
```

---

## 민석 (male02)

### C-2-1. `male02_neutral`

```text
==============================
EXPRESSION — UNREADABLE CALM
==============================

His lips are completely relaxed and unsmiling.
His monolid eyes look toward the viewer with a calm, steady gaze.
His eyelids are naturally relaxed.

He looks emotionally reserved and genuinely difficult to read.

NOT angry. NOT bored. NOT annoyed. NOT sad. NOT arrogant.

He simply does not reveal anything unless something actually
affects him.
```

### C-2-2. `male02_smile` — 한쪽 입꼬리

```text
==============================
EXPRESSION — CROOKED HALF SMILE
==============================

The woman in front of him just said something unexpectedly witty
and he cannot completely suppress his amusement.

Create a CLEARLY VISIBLE asymmetric smile.
One corner of his mouth rises noticeably higher than the other.
The raised corner must be obvious enough to be instantly
distinguishable from his neutral sprite at small on-screen size.

The other corner also softens slightly, so it reads as genuine
amusement rather than sarcasm.

His lips stay closed — no teeth.
The cheek on the raised side lifts slightly.
His monolid eyes soften and narrow visibly from real amusement.
His gaze becomes warmer and more directly focused on the viewer.

It should read as: "Okay, that was actually cute."

IMPORTANT: this must be visibly different from neutral.
Do NOT make the smile microscopic or barely perceptible.

NOT arrogant. NOT mocking. NOT sleazy. NOT villainous.

MICRO-ACTION: an extremely subtle head tilt to one side,
just enough to make the moment feel personal.
Shoulders, torso and arms unchanged.
```

### C-2-3. `male02_close` — 제대로 된 웃음 (이 캐릭터의 보상)

```text
==============================
EXPRESSION — RARE GENUINE SMILE
==============================

For once, he stops trying to hide his reaction.

Give him a clear, genuine, naturally handsome smile.
Both mouth corners rise noticeably.
This smile is significantly broader than his crooked half-smile.
A small natural amount of his upper teeth is visible.
His cheeks lift visibly, and because they do, his monolid eyes
narrow and curve into a clear genuine eye-smile.

His normally sharp impression becomes unexpectedly warm.
His eyes stay directly on the viewer.

The transformation from his neutral expression must be immediately
obvious. He should look surprisingly approachable and briefly
boyish, while keeping his mature, sharp features.

The contrast IS the appeal: normally unreadable, but right now
he is visibly happy because of the viewer.

It should read as: "I didn't know he could smile like that."

NOT a polite smile. NOT a commercial smile. NOT a fashion shoot.
NOT exaggerated laughter.

MICRO-ACTION: his chin lowers very slightly as he smiles.
Shoulders, torso and arms unchanged.
```

### C-2-4. `male02_serious` — 갑자기 진지해짐

```text
==============================
EXPRESSION — SUDDENLY SERIOUS
==============================

Every trace of a smile disappears. His lips close and go still.
His jaw sets slightly.
His monolid eyes lock intensely onto the viewer's eyes.
His eyebrows lower only very slightly.

Something the woman just said unexpectedly hit a nerve.

He is not angry. He suddenly looks completely serious and
emotionally present — his full attention is on her.

It should read as: "Wait. Do you really mean that?"

NOT threatening. NOT hostile. NOT aggressive.

MICRO-ACTION: his chin lifts an extremely small amount while
his gaze stays fixed on the viewer. Nothing below the neck moves.
```

---

## 하준 (male03)

> 이 캐릭터는 **카메라 = 플레이어의 눈**이라는 POV 관계가 특히 중요하다.
> 시선 처리가 이 캐릭터의 전부다.

### C-3-1. `male03_neutral`

```text
==============================
EXPRESSION — ATTENTIVE
==============================

He looks directly into the camera — direct eye contact with the
woman in front of him.

His expression is composed, calm and intellectually curious.
His lips are naturally relaxed, without a smile.
His eyes stay calm behind his glasses.
His gaze is steady, comfortable and attentive.

He looks like he is genuinely processing what the viewer is saying.
Confident, but not cold.

Do NOT make this look like a corporate portrait.
This is a private conversation with someone who interests him.
```

### C-3-2. `male03_smile` — 옅은 미소

```text
==============================
EXPRESSION — RESTRAINED WARM SMILE
==============================

Something the woman just said made him genuinely happy.
His normally composed face visibly softens.

Both mouth corners rise into a clear but restrained smile.
His lips stay closed.
His cheeks lift enough that the expression is clearly
distinguishable from neutral at small on-screen size.
His monolid eyes soften behind his glasses into a restrained
natural eye-smile.

He keeps looking directly into the viewer's eyes.

This is not a socially polite smile. It should feel specifically
directed at this one person.

It should read as: "I enjoy talking to you more than I'm admitting."

MICRO-ACTION: his eyebrows relax slightly and his chin lowers
an extremely subtle amount.
Shoulders, torso, arms, forearms and hands unchanged.
```

### C-3-3. `male03_close` — 표정 관리가 무너지는 순간 (이 캐릭터의 보상)

```text
==============================
EXPRESSION — COMPOSURE SLIPS
==============================

The woman in front of him just said something unexpectedly direct
and flirtatious. For one brief moment his composure slips.

A clearly visible but restrained involuntary smile appears.
His lips stay closed.
One corner of his mouth rises slightly before the other follows,
creating an imperfect, genuine smile.
His cheeks tighten and lift subtly as he tries to suppress it.
His eyebrows lift a small but visible amount in genuine surprise.

His eyes start on the viewer, then shift VERY SLIGHTLY to the side,
as though holding eye contact suddenly became harder.
The shift must stay subtle — he is NOT looking away.

He looks pleased, caught off guard, and slightly self-conscious.

He remains a mature, confident, intelligent adult man.
The appeal is precisely that he normally has excellent control
over his expression.

NOT exaggerated embarrassment. NO anime-style blushing.
NOT socially awkward. NOT childish. NO broad grin.

MICRO-ACTION: his chin dips a small natural amount.
His glasses, head placement, shoulders, torso, arms, forearms
and hands stay exactly where they are.

It should read as: "You actually made this composed man lose
his rhythm for a second."
```

### C-3-4. `male03_serious` — 조용히 진지함

```text
==============================
EXPRESSION — QUIETLY SERIOUS
==============================

His soft expression disappears.
His lips become completely relaxed and unsmiling.
His jaw becomes subtly firmer.
His eyebrows draw together slightly.
His monolid eyes become noticeably more focused behind his glasses.

He looks directly into the viewer's eyes and holds it without
breaking.

He is not angry. He is thinking carefully about something
emotionally important.

It should read as: "I'm taking what you just said seriously."

The intensity comes from concentration and sustained eye contact,
not from aggression.

MICRO-ACTION: his chin raises an extremely subtle amount while
his eyes stay locked on the viewer.
Posture, shoulders, torso, arms, forearms and hands unchanged.
```

---

# D. Unity에 넣는 법

프로젝트의 실제 경로는 다음과 같다.

```text
DatingSim/Assets/Art/Characters/
├── Male01/
│   ├── male01_neutral.png
│   ├── male01_smile.png
│   ├── male01_close.png
│   └── male01_serious.png
├── Male02/
│   └── male02_*.png
└── Male03/
    └── male03_*.png
```

파일명만 맞춰서 폴더에 넣고,
Unity 메뉴 **Tools ▸ DatingSim ▸ Import Character Sprites** 를 누르면
Sprite 임포트 설정과 압축까지 자동으로 잡히고 캐릭터 데이터에 연결된다.

`master.png` 는 게임에 쓰지 않는다. 작업용이므로 `Assets/` 밖에 보관한다.
(Unity 안에 두면 쓰지도 않는 이미지가 빌드에 포함된다.)

---

# E. 최종 체크리스트

## 규격

- [ ] 세 캐릭터 전부 1024 × 1536 인가
- [ ] 머리 상단 Y 위치가 캐릭터 간에도 비슷한가
- [ ] 어깨 폭이 캐릭터 간에도 비슷한가
- [ ] 투명 배경이며 가장자리에 흰/검은 테두리가 없는가

## 동일 캐릭터 내부 (master 대비)

- [ ] 머리 크기가 같은가
- [ ] 눈 위치가 크게 이동하지 않았는가
- [ ] 어깨·팔이 같은 범위까지 보이는가
- [ ] 헤어, 안경, 옷, 체형, 손목시계가 그대로인가
- [ ] 하준의 안경 프레임 모양·두께가 안 바뀌었는가

## 표정이 실제로 구분되는가

- [ ] **썸네일 크기로 축소해서** 봐도 neutral과 smile이 구분되는가
- [ ] 우주: neutral / 활짝 / 수줍음 / 걱정이 확실히 다른가
- [ ] 민석: 무표정 → 한쪽 입꼬리 → 제대로 웃음의 단계가 보이는가
- [ ] 하준: POV 눈맞춤이 살아 있고, close에서 시선이 살짝 흔들리는가

> 마지막 항목이 제일 중요하다.
> 게임 화면에서 캐릭터는 실물보다 훨씬 작게 보인다.
> **모니터에서 100%로 볼 때 겨우 구분되는 차이는 게임에서는 없는 것과 같다.**
> 애매하면 표정을 더 과감하게 벌린다.

## 정렬

AI 이미지 모델은 프롬프트만으로 픽셀 단위 위치를 보장하지 못한다.
표정 4장을 master 위에 겹쳐놓고 **눈 → 턱 → 어깨** 순서로 확인한 뒤,
어긋나면 이동/크기 보정으로 맞춘다.

게임에서 표정이 바뀔 때 얼굴이 미세하게 튀는 것은 플레이어가 바로 알아챈다.
```
