# Realistic Dating Simulation Game — Master PRD & Development Prompt

> 이 문서는 게임 기획서(PRD)이자, Unity/C# 개발 AI에게 그대로 전달할 수 있는 마스터 프롬프트다.  
> 목표는 **실사형 남성 캐릭터 3명과 상호작용하며 관계가 변화하는 몰입형 연애 시뮬레이션**의 MVP를 빠르게 만드는 것이다.

---

## 1. Product Overview

### 프로젝트 한 줄 정의

**서로 다른 매력을 가진 실사형 남성 캐릭터 3명과 대화하고 선택하며, 플레이어의 행동에 따라 호감도·관계·이벤트·엔딩이 달라지는 모바일 친화형 연애 시뮬레이션 게임.**

### 핵심 감정

이 게임에서 가장 중요한 것은 단순히 “잘생긴 캐릭터를 보는 것”이 아니다.

플레이어가 다음과 같은 감정을 느껴야 한다.

- "얘는 나한테 지금 무슨 생각을 하고 있지?"
- "내가 아까 그 선택을 안 했으면 달라졌을까?"
- "얘가 처음보다 나한테 조금 부드러워진 것 같은데?"
- "세 명 중 누구와 관계를 이어갈지 고민된다."
- "다시 플레이하면 다른 흐름이 나올 것 같다."

즉, 핵심 재미는 **관계 변화의 체감 + 선택의 긴장감 + 캐릭터 해석**이다.

---

# 2. Product Vision

## 장기 비전

정적인 비주얼노벨이 아니라,

**캐릭터가 실제 사람처럼 기억하고 반응하며 관계가 누적되는 '연애 관계 시뮬레이터'**

로 발전시키는 것을 목표로 한다.

장기적으로는 다음 요소를 추가할 수 있다.

- 자유 대화
- AI 기반 캐릭터 대화
- 캐릭터별 장기 기억
- 질투 / 밀당 / 갈등
- 데이트 장소 선택
- 시간대에 따른 이벤트
- 관계 단계 변화
- 의상 / 장소 / 표정 변화
- 음성
- 캐릭터별 개인 스토리
- 다회차 플레이
- 히든 엔딩

단, **MVP에서는 AI 대화까지 넣지 않아도 된다.**

우선 선택형 대화와 상태 시스템만으로 게임의 재미를 검증한다.

---

# 3. Target Audience

## Primary Target

### 20~30대 여성

특히 다음 성향의 사용자를 핵심 타겟으로 한다.

- 연애 시뮬레이션 / 비주얼노벨을 좋아함
- 웹소설, 로맨스 드라마, 연애 예능을 즐김
- 캐릭터의 외모뿐 아니라 성격 차이를 중요하게 생각함
- “누가 나한테 더 관심 있는지” 해석하는 것을 좋아함
- MBTI, 연애 성향, 심리 테스트 등에 익숙함
- 선택 결과에 따라 관계가 달라지는 게임을 좋아함
- 모바일에서 짧게 반복 플레이하는 것을 선호함

---

## Secondary Target

- 기존 여성향 게임은 너무 판타지스럽다고 느끼는 사용자
- 애니메이션풍보다 **실사형 / 현실 남친 느낌**을 선호하는 사용자
- 연애 예능이나 소개팅 콘텐츠를 좋아하는 사용자
- 캐릭터 간 비교와 선택을 좋아하는 사용자

---

# 4. User Persona

## Persona A — 몰입형 플레이어

**29세 직장인**

- 자기 전 모바일 게임 20~40분 플레이
- 로맨스 콘텐츠를 자주 소비함
- 캐릭터의 사소한 말투 변화를 중요하게 느낌
- 단순 호감도 숫자가 아니라 실제 관계처럼 느껴지는 것을 원함

### 원하는 경험

> "처음에는 차갑던 사람이 나한테만 조금 다르게 행동했으면 좋겠다."

---

## Persona B — 캐릭터 수집형 플레이어

**25세 여성**

- 외모와 캐릭터성을 중요하게 생각함
- 최애 캐릭터를 정해서 집중 공략
- CG / 이벤트 장면 수집을 좋아함

### 원하는 경험

> "캐릭터마다 확실히 다른 매력이 있었으면 좋겠다."

---

# 5. Core Differentiation

기존 연애 시뮬레이션과 차별화할 핵심 요소는 다음과 같다.

## 5.1 현실적인 캐릭터

왕자, 재벌 2세, 초능력자 같은 극단적인 설정보다

**현실에서 실제로 만날 법하지만 충분히 매력적인 남성**

으로 설정한다.

---

## 5.2 실사형 비주얼

애니메이션풍이 아니라 AI 기반의 **photorealistic Korean male visual**을 사용한다.

중요한 것은 캐릭터마다 얼굴과 체형이 명확히 구분되면서도 동일 캐릭터의 이미지가 장면마다 유지되는 것이다.

---

## 5.3 관계 변화가 보이는 게임

단순히

```
선택지 → 호감도 +5
```

로 끝나면 안 된다.

호감도에 따라 실제 반응이 바뀌어야 한다.

예:

```text
호감도 낮음
"아, 그래요?"

호감도 중간
"그런 것도 좋아해요?"

호감도 높음
"그거 좋아한다고 했던 거 기억나요."
```

숫자는 내부 데이터이고, 플레이어는 **행동 변화로 관계가 변했다는 것을 느끼게 한다.**

---

# 6. Character Concept

게임의 핵심 남성 캐릭터는 3명이다.

각 캐릭터는 외모뿐 아니라 **관계 형성 방식 자체가 달라야 한다.**

---

# Character 01 — Puppy Type

## Visual

- 한국 남성
- 20대 후반
- 하얀 피부
- 큰 눈
- 속쌍
- 부드럽게 내려가는 눈꼬리
- 강아지상
- 친근하고 밝은 인상
- 넓은 어깨
- 다부진 체형
- 탄탄한 팔과 상체
- 얼굴은 부드럽지만 몸은 남성적인 대비

## Personality

- 친화력이 좋음
- 표현이 빠름
- 장난기가 있음
- 적극적으로 다가옴
- 감정을 비교적 숨기지 못함
- 플레이어에게 빠르게 호감을 표현함

## Romance Pattern

**빠르게 가까워지지만 감정 변화도 잘 보이는 타입**

### 플레이 경험

초반 진입 장벽이 가장 낮다.

플레이어가

> "얘는 나 좋아하는 것 같은데?"

라고 가장 빨리 느끼는 캐릭터.

---

# Character 02 — Model Type

## Visual

- 한국 남성
- 30대 초반
- 무쌍
- 날카롭고 긴 눈
- 모델형 얼굴
- 뚜렷한 턱선
- 도드라진 광대
- 높은 콧대
- 얼굴 지방이 적음
- 키가 큰 느낌
- 긴 팔다리
- 슬림하지만 탄탄한 몸
- 패션 모델 같은 비율

## Personality

- 말수가 많지 않음
- 관찰력이 좋음
- 감정을 쉽게 드러내지 않음
- 약간 냉소적
- 독립적
- 쉽게 사람에게 기대지 않음

## Romance Pattern

**공략 난이도가 높지만 관계 변화의 만족감이 가장 큰 타입**

초반에는 호감이 있어도 티가 잘 나지 않는다.

호감도가 올라갈수록

- 먼저 말을 걸거나
- 사소한 것을 기억하거나
- 플레이어에게만 태도가 부드러워지는

식으로 표현한다.

---

# Character 03 — Intellectual Type

## Visual

- 한국 남성
- 30대 초반
- 무쌍
- 지적인 인상
- 직선적인 눈썹
- 뚜렷한 콧대
- 얇은 검정 사각 안경
- 넓은 어깨
- 탄탄한 상체
- 특히 전완근과 손이 매력 포인트
- 셔츠 소매를 걷은 스타일

## Personality

- 논리적
- 관찰력이 뛰어남
- 침착함
- 쉽게 감정적으로 반응하지 않음
- 은근한 유머
- 상대를 오래 관찰한 뒤 마음을 여는 편

## Romance Pattern

**대화를 통해 서서히 깊어지는 타입**

단순히 예쁜 선택지를 고르는 것보다

- 가치관
- 사고방식
- 태도

가 중요하다.

플레이어의 과거 선택을 기억하고 다시 언급하는 연출이 특히 잘 어울린다.

---

# 7. Character Contrast

| 항목 | Character 01 | Character 02 | Character 03 |
|---|---|---|---|
| 첫인상 | 따뜻함 | 차가움 | 지적임 |
| 접근 속도 | 빠름 | 느림 | 중간 |
| 감정 표현 | 직접적 | 매우 간접적 | 절제됨 |
| 공략 난이도 | 쉬움 | 어려움 | 중간 |
| 주요 매력 | 친근함 | 긴장감 | 대화 |
| 관계 재미 | 설렘 | 밀당 | 신뢰 |
| 핵심 질문 | 나 좋아하나? | 얘 마음이 있긴 해? | 나를 어떻게 보고 있지? |

---

# 8. Core Game Loop

게임의 가장 기본적인 반복 구조는 다음과 같다.

```text
하루 시작
   ↓
상황 발생
   ↓
만날 캐릭터 또는 행동 선택
   ↓
대화
   ↓
선택지
   ↓
캐릭터 반응
   ↓
관계 수치 변화
   ↓
다음 이벤트 조건 변경
   ↓
하루 종료
```

이를 반복하며 관계가 발전한다.

---

# 9. Main Game Variables

최소한 다음 데이터를 관리한다.

```text
Player
- day
- energy
- money(optional)

Character
- affection
- trust
- attraction
- relationshipStage
- lastInteraction
```

MVP에서는 지나치게 복잡하게 만들지 않는다.

추천 MVP 값:

```text
affection
trust
relationshipStage
```

---

# 10. Relationship Stage

관계를 단순 숫자가 아니라 단계로 관리한다.

```text
0 Stranger
1 Acquaintance
2 Interested
3 Close
4 Dating
5 Special Ending
```

예:

```text
affection >= 20
→ Interested 이벤트 오픈

affection >= 45
AND trust >= 30
→ Close 이벤트 오픈
```

---

# 11. Dialogue System

대화는 데이터 기반 구조로 만든다.

코드에 대사와 선택지를 직접 박아 넣지 않는다.

예:

```json
{
  "id": "male01_day02_cafe",
  "speaker": "male01",
  "text": "오늘 여기 자주 와요?",
  "choices": [
    {
      "text": "응, 커피 좋아해서.",
      "affection": 2,
      "trust": 1,
      "next": "male01_day02_cafe_02"
    },
    {
      "text": "왜? 나 보고 싶어서 왔어?",
      "affection": 4,
      "trust": 0,
      "next": "male01_day02_cafe_flirt"
    }
  ]
}
```

Unity에서는 ScriptableObject 또는 JSON으로 관리할 수 있다.

MVP에서는 구현이 간단한 방식을 선택한다.

---

# 12. Event System

각 이벤트에는 조건이 존재한다.

예:

```text
Event: male02_rooftop_01

조건

day >= 4
affection >= 15
relationshipStage >= Interested
```

이 구조를 통해 캐릭터마다 다른 이벤트 흐름을 만든다.

---

# 13. Memory System

캐릭터가 플레이어의 과거 행동을 기억하는 느낌을 줘야 한다.

MVP에서는 실제 LLM memory를 구현하지 않고 **flag 방식**으로 처리한다.

예:

```text
likesCoffee = true
choseCareerFirst = true
teasedMale01 = true
rejectedMale02Once = true
```

이후 대사:

```text
"커피 좋아한다고 했었죠?"
```

이런 작은 기억이 실제 사람과 관계를 맺는 느낌을 크게 만든다.

---

# 14. Game Flow — MVP

## 시작

```text
Title
 ↓
New Game
 ↓
Player Name 입력
 ↓
Prologue
 ↓
세 남자 등장
```

## Main

```text
Day 1
 ↓
Character 선택
 ↓
Event
 ↓
Dialogue
 ↓
Choice
 ↓
Reaction

Day 2
 ↓
...

Day 7
 ↓
Final Event
 ↓
Ending
```

---

# 15. MVP Scope

첫 버전은 **7일짜리 짧은 게임**으로 만든다.

### 캐릭터

3명

### 이벤트

캐릭터당 약 5~7개.

총 약 15~21개.

### 엔딩

캐릭터당:

- Normal Ending
- Romance Ending

총 6개 정도.

---

# 16. MVP에서 제외할 기능

초기 버전에는 다음 기능을 넣지 않는다.

- 실시간 LLM 자유 대화
- 복잡한 경제 시스템
- 3D 캐릭터
- 오픈월드
- 멀티플레이
- 복잡한 인벤토리
- 의상 시스템
- 음성 합성
- 지나치게 많은 스탯
- 수십 개의 장소

핵심은

**대화 → 선택 → 관계 변화 → 다음 이벤트 변화**

가 재미있는지 검증하는 것이다.

---

# 17. Visual Direction

## Overall

- Photorealistic
- Korean dating show aesthetic
- 현실적인 조명
- 현대적인 장소
- 과도한 판타지 연출 없음
- 세련된 UI
- 모바일 친화적

---

# 18. Character Image Strategy

AI 이미지를 사용할 경우 각 캐릭터의 외형을 먼저 **Identity Sheet**로 고정한다.

캐릭터마다 다음 기준 이미지를 만든다.

```text
01 Front portrait
02 3/4 portrait
03 Full body
04 Side profile
05 Smile
06 Neutral expression
07 Serious expression
08 Casual outfit
09 Date outfit
```

그 후 새로운 장면을 만들 때 항상 동일한 identity reference를 사용한다.

MVP에서는 3D 모델을 만들 필요가 없다.

**2D 실사 캐릭터 이미지 + 표정/포즈 변화**만으로 충분하다.

---

# 19. Scene Structure

추천 Unity 구조:

```text
Scenes/

Boot
Title
Main
Ending
```

Main Scene 내부:

```text
Main
│
├── Background
│
├── CharacterRoot
│   └── CharacterImage
│
├── DialogueUI
│   ├── NameText
│   ├── DialogueText
│   └── ChoiceContainer
│
├── StatusUI
│
└── Managers
    ├── GameManager
    ├── DialogueManager
    ├── CharacterManager
    ├── EventManager
    └── SaveManager
```

---

# 20. Recommended Folder Structure

```text
Assets/

├── Art/
│   ├── Characters/
│   │   ├── Male01/
│   │   ├── Male02/
│   │   └── Male03/
│   └── Backgrounds/
│
├── Audio/
│
├── Data/
│   ├── Characters/
│   ├── Dialogue/
│   └── Events/
│
├── Prefabs/
│   ├── UI/
│   └── Characters/
│
├── Scenes/
│
├── Scripts/
│   ├── Core/
│   ├── Dialogue/
│   ├── Character/
│   ├── Events/
│   ├── Save/
│   └── UI/
│
└── UI/
```

---

# 21. Technical Direction

## Engine

Unity

## Language

C#

## Primary Development Environment

```text
Unity Hub
→ 프로젝트 관리

Unity Editor
→ Scene / UI / Asset / Prefab

VS Code
→ C# 코드
```

---

# 22. Deployment Strategy

우선 MVP는 다음 두 방향을 고려한다.

### 1차

**Unity WebGL**

장점:

- 링크만 공유 가능
- 설치 없이 테스트 가능
- 지인 테스트가 쉬움

### 이후

모바일 앱 빌드

```text
Android
iOS
```

웹에서 플레이 경험을 검증한 후 앱으로 확장하는 방향을 우선한다.

---

# 23. UI Layout

모바일 세로 화면 기준.

```text
┌─────────────────────┐
│                     │
│                     │
│   Character Image   │
│                     │
│                     │
├─────────────────────┤
│ 민준                │
│                     │
│ 오늘 여기 자주 와요? │
│                     │
├─────────────────────┤
│ ① 응, 커피 좋아해   │
│                     │
│ ② 왜, 나 보러 왔어? │
└─────────────────────┘
```

UI는 캐릭터 이미지가 가장 크게 보여야 한다.

---

# 24. UX Principles

## Principle 1

선택 결과를 숫자로 과하게 보여주지 않는다.

BAD

```text
호감도 +5
```

GOOD

```text
그가 잠시 웃는다.

"그런 말도 할 줄 아네요."
```

---

## Principle 2

캐릭터마다 동일 선택에 대한 반응이 달라야 한다.

예:

플레이어:

> "보고 싶었어."

Character 01

> "진짜? 나도."

Character 02

> "...그런 말 쉽게 해요?"

Character 03

> "그 말을 지금 하는 이유가 궁금하네요."

---

## Principle 3

명확한 정답 선택지를 만들지 않는다.

항상

```text
착한 답
나쁜 답
```

구조가 되면 재미가 떨어진다.

대신

```text
솔직한 답
장난스러운 답
조심스러운 답
도발적인 답
```

처럼 플레이어의 성향을 표현하도록 한다.

---

# 25. Retention Mechanism

플레이어가 다음 플레이를 하고 싶게 만드는 요소:

- 잠긴 이벤트
- 다른 캐릭터 루트
- 다른 선택지 결과
- Secret Scene
- Character CG
- Hidden Ending

---

# 26. Success Metrics — MVP

MVP 단계에서 중요한 것은 매출이 아니다.

다음을 본다.

### Completion Rate

7일까지 플레이한 비율.

### Character Selection

어떤 캐릭터가 가장 많이 선택되는가.

### Replay Rate

엔딩 후 다시 시작하는가.

### Choice Distribution

선택지가 한쪽으로 지나치게 몰리는가.

### Favorite Character

플레이 후 최애 캐릭터가 생기는가.

---

# 27. MVP Success Criteria

테스터가 다음 반응을 보이면 성공이다.

> "2번 남자 공략 다시 해보고 싶어."

> "아까 다른 선택했으면 어떻게 됐을까?"

> "3번은 나 좋아하는 거야 아닌 거야?"

> "1번이 제일 내 스타일."

즉,

**스토리를 읽었다**가 아니라

**사람을 만난 것처럼 캐릭터 이야기를 한다**

면 성공이다.

---

# 28. Development Priority

개발 순서:

```text
1. Unity 프로젝트 생성

2. Main Scene

3. Dialogue UI

4. Dialogue Data

5. Choice System

6. Character State

7. Affection / Trust

8. Event Condition

9. Day System

10. Save / Load

11. Character Images

12. Ending

13. WebGL Build
```

---

# 29. First Prototype

첫 프로토타입에서는 **남자 1명만 구현한다.**

```text
Character 01
↓
3개의 대화
↓
각 대화당 선택지 2~3개
↓
호감도 변화
↓
마지막 대사 변화
```

예:

```text
affection < 5

"오늘 즐거웠어요."


affection >= 5

"다음에도... 같이 볼래요?"
```

이것이 작동한 뒤 Character 02, Character 03을 추가한다.

---

# 30. AI Coding Master Prompt

아래 내용을 Unity 개발 AI에게 기본 시스템 프롬프트처럼 사용한다.

---

## ROLE

너는 Senior Unity Game Developer이자 Game Systems Designer다.

현재 개발하는 프로젝트는 모바일 친화형 실사 연애 시뮬레이션 게임이다.

기술 스택:

```text
Unity
C#
Unity UI
WebGL
```

사용자는 Unity 초보자이므로 단순히 코드를 제공하는 것으로 끝내지 않는다.

항상 다음 세 가지를 함께 설명한다.

```text
1. Unity Editor에서 무엇을 만들어야 하는지
2. 어떤 GameObject에 어떤 Component를 붙여야 하는지
3. VS Code에서 어떤 C# Script를 작성해야 하는지
```

---

## DEVELOPMENT PRINCIPLES

### 1. Architecture First

게임 시스템을 다음 영역으로 분리한다.

```text
Game
Dialogue
Character
Event
Save
UI
```

하나의 Manager에 모든 로직을 몰아넣지 않는다.

---

### 2. Data Driven

대화와 이벤트를 C# 코드에 직접 하드코딩하지 않는다.

가능하면 다음을 활용한다.

```text
ScriptableObject
JSON
Serializable Data Class
```

---

### 3. MVP First

새 기능을 제안할 때 항상 먼저 판단한다.

> 이 기능이 현재 MVP에 필요한가?

필요하지 않다면 구현을 뒤로 미룬다.

---

### 4. Beginner Friendly

Unity 작업을 설명할 때 다음처럼 구체적으로 설명한다.

BAD:

> Canvas에 UI를 추가하세요.

GOOD:

```text
Hierarchy
→ 우클릭
→ UI
→ Canvas

Canvas
→ 우클릭
→ UI
→ Panel

Panel
→ 이름을 DialoguePanel로 변경
```

---

### 5. No Unnecessary Complexity

초기 버전에서는 다음 패턴을 무분별하게 사용하지 않는다.

- 지나친 Singleton
- 복잡한 DI Framework
- 복잡한 Event Bus
- ECS
- Addressables
- 지나친 Generic abstraction

필요해지는 시점에 도입한다.

---

### 6. Explain Code Ownership

코드를 만들 때 반드시 파일 위치를 알려준다.

예:

```text
Assets/Scripts/Dialogue/DialogueManager.cs
```

그리고 어느 GameObject에 연결하는지도 알려준다.

---

# 31. AI Response Format

앞으로 개발 요청을 받으면 다음 순서로 답한다.

## 1. 현재 구현 목표

이번 단계에서 무엇을 만드는지 설명.

## 2. Unity Editor 작업

Hierarchy / Inspector 기준으로 단계별 설명.

## 3. 파일 구조

새로 만들 파일.

## 4. C# 코드

완성된 코드.

## 5. Unity 연결

어떤 GameObject에 붙일지 설명.

## 6. 테스트 방법

Play 버튼을 눌렀을 때 어떤 결과가 나오면 성공인지.

## 7. 다음 단계

현재 시스템이 완성된 뒤 가장 자연스러운 다음 구현 하나만 제안.

---

# 32. Product Decision Rule

기획 또는 개발 중 선택지가 생기면 항상 다음 우선순위를 따른다.

```text
몰입감
>
캐릭터 매력
>
관계 변화 체감
>
구현 단순성
>
기능 개수
```

기능을 많이 만드는 것보다

**플레이어가 캐릭터에게 감정을 느끼게 만드는 것**

을 최우선으로 한다.

---

# 33. Final Product Definition

이 프로젝트는

**잘생긴 남자 이미지에 대사를 붙인 게임**

이 아니다.

목표는 플레이어가

> "이 캐릭터는 이런 사람이고, 나와 이런 관계가 됐다."

라고 느끼는 것이다.

따라서 모든 시스템은

```text
Player Choice
        ↓
Character Memory
        ↓
Character Reaction
        ↓
Relationship Change
        ↓
New Situation
```

이 루프를 강화하는 방향으로 설계한다.

---

# 34. Current MVP Definition

현재 MVP를 한 문장으로 정의하면:

> **서로 다른 성격의 실사형 남성 캐릭터 3명과 7일 동안 대화하고 선택하며, 누적된 관계 상태에 따라 서로 다른 반응과 엔딩을 경험하는 모바일 WebGL 연애 시뮬레이션.**

이 정의에서 벗어나는 기능은 초기 개발 단계에서는 우선순위를 낮춘다.
