using System;
using UnityEngine;

namespace DatingSim.Environment
{
    /// <summary>
    /// 대사 데이터의 background 키("cafe", "bar" …)에 맞춰 3D 세트를 켜고 끈다.
    ///
    /// 캐릭터는 계속 2D 사진(UI Image)이고, 그 뒤를 3D 공간이 채운다.
    /// Canvas가 Screen Space - Overlay라서 UI는 항상 3D 위에 그려진다.
    /// 배경 Image만 꺼주면 카메라가 찍는 3D 장면이 그대로 비친다.
    ///
    /// 세트가 하나도 없으면 아무 일도 하지 않는다.
    /// 즉, 3D 세트를 만들기 전까지는 기존 2D 배경 그대로 돌아간다.
    /// </summary>
    public class BackgroundManager : MonoBehaviour
    {
        public static BackgroundManager Instance { get; private set; }

        [Serializable]
        public class Environment
        {
            [Tooltip("대사 JSON의 background 값과 똑같이 적는다. 예: cafe, bar, street")]
            public string key;
            [Tooltip("이 장소의 3D 오브젝트를 전부 담은 부모 GameObject")]
            public GameObject root;
            [Tooltip("비워두면 기본 카메라 위치를 쓴다")]
            public Transform cameraAnchor;
        }

        [Header("장소")]
        public Environment[] environments = new Environment[0];

        [Header("카메라")]
        public Camera environmentCamera;

        [Tooltip("숨을 쉬는 듯한 아주 작은 카메라 흔들림. 정지 화면 티를 없애준다.")]
        public bool subtleDrift = true;
        public float driftAmount = 0.06f;
        public float driftSpeed = 0.25f;

        Vector3 _cameraBase;
        Quaternion _cameraBaseRotation;
        string _current;

        void Awake()
        {
            Instance = this;
            if (environmentCamera == null) environmentCamera = Camera.main;
            if (environmentCamera != null)
            {
                _cameraBase = environmentCamera.transform.position;
                _cameraBaseRotation = environmentCamera.transform.rotation;
            }
            foreach (var e in environments)
                if (e?.root != null) e.root.SetActive(false);
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void LateUpdate()
        {
            if (!subtleDrift || environmentCamera == null) return;

            // 두 개의 다른 주기를 겹쳐서 규칙적으로 보이지 않게 한다.
            float t = Time.time * driftSpeed;
            var offset = new Vector3(
                Mathf.Sin(t) * driftAmount,
                Mathf.Sin(t * 0.73f) * driftAmount * 0.5f,
                0f);

            environmentCamera.transform.position = _cameraBase + offset;
        }

        /// <summary>해당 키의 3D 세트로 전환한다. 세트가 없으면 false.</summary>
        public bool Show(string key)
        {
            if (string.IsNullOrEmpty(key) || environments == null || environments.Length == 0) return false;
            if (key == _current) return true;

            Environment match = null;
            foreach (var e in environments)
            {
                if (e == null || e.root == null) continue;
                if (e.key == key) match = e;
            }
            if (match == null) return false;

            foreach (var e in environments)
                if (e?.root != null) e.root.SetActive(e == match);

            if (environmentCamera != null && match.cameraAnchor != null)
            {
                _cameraBase = match.cameraAnchor.position;
                _cameraBaseRotation = match.cameraAnchor.rotation;
                environmentCamera.transform.position = _cameraBase;
                environmentCamera.transform.rotation = _cameraBaseRotation;
            }

            _current = key;
            return true;
        }

        /// <summary>이 장소의 3D 세트가 준비돼 있는지.</summary>
        public bool Has(string key)
        {
            if (string.IsNullOrEmpty(key) || environments == null) return false;
            foreach (var e in environments)
                if (e != null && e.root != null && e.key == key) return true;
            return false;
        }
    }
}
