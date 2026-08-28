using DatingSim.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DatingSim.Core
{
    /// <summary>Boot 씬에 붙인다. GameManager를 살려두고 Title로 넘어간다.</summary>
    public class Bootstrap : MonoBehaviour
    {
        void Start()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            // 처음 켠 사람은 타이틀 없이 곧바로 친구의 카톡부터 본다.
            SceneManager.LoadScene(SaveManager.HasSave()
                ? GameConfig.SceneTitle
                : GameConfig.ScenePrologue);
        }
    }
}
