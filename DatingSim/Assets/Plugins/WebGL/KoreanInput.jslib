// Unity WebGL의 InputField는 브라우저 IME의 조합(composition) 이벤트를 받지 못한다.
// 그래서 한글을 치면 "한"이 아니라 "ㅎㅏㄴ"으로 들어간다.
// 해결책은 진짜 HTML <input>을 캔버스 위에 띄워서 브라우저에게 입력을 맡기는 것.
mergeInto(LibraryManager.library, {

  KRInput_Open: function (placeholderPtr, maxLength) {
    if (document.getElementById('kr-input-wrap')) return;

    var placeholder = UTF8ToString(placeholderPtr);
    window.__krDone = false;
    window.__krValue = '';

    var wrap = document.createElement('div');
    wrap.id = 'kr-input-wrap';
    wrap.style.cssText =
      'position:fixed;left:0;right:0;bottom:0;z-index:99999;' +
      'display:flex;gap:10px;padding:14px;box-sizing:border-box;' +
      'background:#ffffff;box-shadow:0 -2px 12px rgba(0,0,0,0.18);' +
      'font-family:-apple-system,BlinkMacSystemFont,"Apple SD Gothic Neo","Malgun Gothic",sans-serif;';

    var input = document.createElement('input');
    input.id = 'kr-input';
    input.type = 'text';
    input.maxLength = maxLength > 0 ? maxLength : 8;
    input.placeholder = placeholder;
    input.autocomplete = 'off';
    input.style.cssText =
      'flex:1;min-width:0;font-size:18px;padding:14px 16px;' +
      'border:1px solid #e2e2e2;border-radius:10px;outline:none;' +
      'background:#f7f7f7;color:#1a1a1a;';

    var button = document.createElement('button');
    button.type = 'button';
    button.textContent = '전송';
    button.style.cssText =
      'font-size:18px;font-weight:600;padding:14px 24px;border:0;border-radius:10px;' +
      'background:#FEE500;color:#1a1a1a;cursor:pointer;white-space:nowrap;';

    var submit = function () {
      if (window.__krDone) return;
      var v = input.value || '';
      // macOS는 한글을 분해형(NFD)으로 넘기는 경우가 있다.
      // 그러면 "한"이 ㅎ+ㅏ+ㄴ 세 코드포인트로 저장되고,
      // TMP는 자모를 합쳐 그리지 않으므로 화면에 낱자로 보인다.
      // 조합형(NFC)으로 정규화해서 넘긴다.
      if (v.normalize) v = v.normalize('NFC');
      window.__krValue = v;
      window.__krDone = true;
    };

    button.addEventListener('click', submit);

    // 한글 조합 중의 Enter는 "글자 확정"이지 "전송"이 아니다.
    // isComposing을 확인하지 않으면 첫 글자를 치자마자 전송돼버린다.
    input.addEventListener('keydown', function (e) {
      if (e.key === 'Enter' && !e.isComposing && e.keyCode !== 229) submit();
    });

    wrap.appendChild(input);
    wrap.appendChild(button);
    document.body.appendChild(wrap);

    setTimeout(function () { input.focus(); }, 60);
  },

  KRInput_IsDone: function () {
    return window.__krDone ? 1 : 0;
  },

  KRInput_GetValue: function () {
    var s = window.__krValue || '';
    var size = lengthBytesUTF8(s) + 1;
    var ptr = _malloc(size);
    stringToUTF8(s, ptr, size);
    return ptr;
  },

  KRInput_Free: function (ptr) {
    _free(ptr);
  },

  KRInput_Close: function () {
    var wrap = document.getElementById('kr-input-wrap');
    if (wrap && wrap.parentNode) wrap.parentNode.removeChild(wrap);
    window.__krDone = false;
    window.__krValue = '';
  }
});
