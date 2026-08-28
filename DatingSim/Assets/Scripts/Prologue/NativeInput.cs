using System.Runtime.InteropServices;

namespace DatingSim.Prologue
{
    /// <summary>
    /// WebGL에서 한글을 제대로 받기 위한 브라우저 입력 브릿지.
    /// Unity의 InputField는 IME 조합 이벤트를 못 받아 "한"이 "ㅎㅏㄴ"으로 들어간다.
    /// 에디터·데스크톱에서는 이 클래스가 아무것도 하지 않고, 기존 InputField를 그대로 쓴다.
    /// </summary>
    public static class NativeInput
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void KRInput_Open(string placeholder, int maxLength);
        [DllImport("__Internal")] static extern int KRInput_IsDone();
        [DllImport("__Internal")] static extern System.IntPtr KRInput_GetValue();
        [DllImport("__Internal")] static extern void KRInput_Free(System.IntPtr ptr);
        [DllImport("__Internal")] static extern void KRInput_Close();

        public const bool Supported = true;

        public static void Open(string placeholder, int maxLength) => KRInput_Open(placeholder, maxLength);
        public static bool IsDone() => KRInput_IsDone() != 0;

        public static string GetValue()
        {
            var ptr = KRInput_GetValue();
            if (ptr == System.IntPtr.Zero) return string.Empty;

            string value = Marshal.PtrToStringUTF8(ptr) ?? string.Empty;
            KRInput_Free(ptr);
            return value;
        }

        public static void Close() => KRInput_Close();
#else
        public const bool Supported = false;

        public static void Open(string placeholder, int maxLength) { }
        public static bool IsDone() => true;
        public static string GetValue() => string.Empty;
        public static void Close() { }
#endif
    }
}
