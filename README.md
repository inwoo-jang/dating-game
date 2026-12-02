# 7일의 거리

서로 다른 매력을 가진 실사형 남성 캐릭터 3명과 7일 동안 대화하고 선택하며,
누적된 관계 상태에 따라 다른 반응과 엔딩을 경험하는 모바일 WebGL 연애 시뮬레이션.

**▶ 플레이: https://inwoo-jang.github.io/dating-game/**

---

## 지금 되는 것

```
알림 배너 → 친구의 소개팅 톡 → 이름 입력
   → Day 1~7 (캐릭터 선택 → 소개팅/이벤트 → 대화 → 선택 → 관계 변화)
   → 엔딩 4종
```

- 선택이 `affection` / `trust` / `attraction` 세 축을 따로 움직인다
- 그 수치가 **다음 대사를 바꾼다** (`variants`) — 숫자는 화면에 안 보인다
- 플래그로 캐릭터가 과거를 기억한다 (`male01_drank`, `sharedUmbrella` …)
- 저녁 소개팅에서 술을 마시면 연출과 톤이 바뀐다 (`attraction` 급상승)
- 세이브/로드 (에디터는 파일, WebGL은 PlayerPrefs 자동 전환)

## 캐릭터

| | 이름 | 타입 | 공략 |
|---|---|---|---|
| 01 | 우주 (28) | 강아지상 / 헬스 트레이너 | 쉬움 — 감정을 못 숨김 |
| 02 | 민석 (32) | 모델형 / 패션 브랜드 MD | 어려움 — 갭이 보상 |
| 03 | 하준 (33) | 지적인 인상 / 변리사 | 중간 — 대화로 깊어짐 |

## 폴더

```
DatingSim/              Unity 6000.5.10f1 프로젝트
├── Assets/Resources/Data/    ★ 대사·이벤트 JSON — 스토리 작업은 전부 여기서
├── Assets/Scripts/           Core / Character / Dialogue / Events / Prologue / Save / UI
└── Assets/Editor/            셋업·빌드 툴 (게임에 포함되지 않음)
plan/                   PRD
캐릭터/                  캐릭터 원본 이미지 + 표정 생성 프롬프트
docs/                   WebGL 빌드 결과물 (GitHub Pages가 서빙)
```

## 개발

Unity Hub에서 `DatingSim` 폴더를 열고:

| 메뉴 | 하는 일 |
|---|---|
| `Tools ▸ DatingSim ▸ Build Project Skeleton` | 캐릭터 애셋 + 씬 5개 생성 |
| `Tools ▸ DatingSim ▸ Create Korean Font Asset` | 한글 TMP 폰트 생성 |
| `Tools ▸ DatingSim ▸ Import Character Sprites` | 표정 이미지 자동 연결 |
| `Tools ▸ DatingSim ▸ Build WebGL` | `docs/` 로 빌드 |

자세한 셋업은 [DatingSim/README.md](DatingSim/README.md).

## 배포

`docs/` 폴더를 GitHub Pages가 그대로 서빙한다.

```bash
# Unity에서 Tools ▸ DatingSim ▸ Build WebGL 실행 후
git add docs && git commit -m "deploy" && git push
```

## 만든 범위와 한계

- 개인 프로젝트다. 게임 기획, 호감·신뢰·끌림 세 축에 따른 대화 분기 설계, Unity 구현과 WebGL 배포를 직접 했다.
- 캐릭터 이미지는 AI 생성물이다.
- 7일 진행과 엔딩 4종까지 구현했다. 외부 사용자 테스트는 하지 않았다.

## 라이선스 / 크레딧

- 폰트: [Nanum Gothic](https://fonts.google.com/specimen/Nanum+Gothic) (SIL Open Font License 1.1)
- 캐릭터 이미지: AI 생성물
