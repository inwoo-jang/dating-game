using System.Collections.Generic;
using DatingSim.Character;
using DatingSim.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DatingSim.Core
{
    /// <summary>씬을 넘나들며 살아남는 유일한 전역 오브젝트. 상태 보관과 하루 진행만 담당한다.</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Characters (3명 등록)")]
        public List<CharacterData> characters = new List<CharacterData>();

        public GameState State { get; private set; } = new GameState();

        /// <summary>엔딩 씬이 읽어갈 대상 캐릭터 id.</summary>
        public string EndingCharacterId { get; set; }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public CharacterData GetData(string id)
        {
            foreach (var c in characters)
                if (c != null && c.id == id) return c;
            return null;
        }

        public void NewGame(string playerName)
        {
            State = new GameState { playerName = string.IsNullOrWhiteSpace(playerName) ? "나" : playerName.Trim() };
            foreach (var c in characters)
                if (c != null) State.GetCharacter(c.id);
        }

        public bool LoadGame()
        {
            var loaded = SaveManager.Load();
            if (loaded == null) return false;
            State = loaded;
            return true;
        }

        public void SaveGame() => SaveManager.Save(State);

        /// <summary>하루 종료. 마지막 날이면 엔딩으로 넘긴다.</summary>
        public void EndDay()
        {
            State.day++;
            SaveGame();

            if (State.day > GameConfig.FinalDay)
            {
                EndingCharacterId = ResolveEndingCharacter();
                SceneManager.LoadScene(GameConfig.SceneEnding);
            }
        }

        /// <summary>가장 관계가 깊은 캐릭터를 엔딩 상대로 고른다.</summary>
        public string ResolveEndingCharacter()
        {
            CharacterState best = null;
            foreach (var c in State.characters)
            {
                if (best == null || Score(c) > Score(best)) best = c;
            }
            return best != null ? best.id : null;
        }

        static int Score(CharacterState c) => c.affection * 2 + c.trust + c.attraction;

        public void GoToTitle() => SceneManager.LoadScene(GameConfig.SceneTitle);
        public void GoToMain() => SceneManager.LoadScene(GameConfig.SceneMain);
        public void GoToPrologue() => SceneManager.LoadScene(GameConfig.ScenePrologue);
    }
}
