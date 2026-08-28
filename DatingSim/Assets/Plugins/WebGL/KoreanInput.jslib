// Unity WebGL의 InputField는 브라우저 IME의 조합(composition) 이벤트를 받지 못한다.
// 그래서 한글을 치면 "한"이 아니라 "ㅎㅏㄴ"으로 들어간다.
// 해결책은 진짜 HTML <input>을 캔버스 위에 띄워서 브라우저에게 입력을 맡기는 것.
//
// 모바일에서 특히 조심해야 할 것들:
//  1) focus()는 사용자 제스처 안에서 호출해야 키보드가 올라온다.
//     코루틴에서 자동 호출한 focus()는 무시되므로, 화면을 덮는 배경을 두고
//     아무 곳이나 탭하면 focus 되도록 한다. (그 탭이 제스처가 된다)
//  2) Unity 캔버스가 터치를 가로채지 않도록 오버레이에서 전파를 끊는다.
//  3) 소프트 키보드가 올라오면 화면 하단이 가려진다.
//     visualViewport로 실제 보이는 영역을 따라가게 한다.
mergeInto(LibraryManager.library, {

  KRInput_Open: function (placeholderPtr, maxLength) {
    if (document.getElementById('kr-input-backdrop')) return;

    var placeholder = UTF8ToString(placeholderPtr);
    window.__krDone = false;
    window.__krValue = '';

    var backdrop = document.createElement('div');
    backdrop.id = 'kr-input-backdrop';
    backdrop.style.cssText =
      'position:fixed;left:0;top:0;right:0;bottom:0;z-index:2147483647;' +
      'display:flex;align-items:center;justify-content:center;' +
      'background:rgba(0,0,0,0.55);-webkit-tap-highlight-color:transparent;' +
      'touch-action:manipulation;' +
      'font-family:-apple-system,BlinkMacSystemFont,"Apple SD Gothic Neo","Malgun Gothic",sans-serif;';

    var card = document.createElement('div');
    card.style.cssText =
      'width:min(86vw,420px);background:#fff;border-radius:18px;padding:22px;' +
      'box-shadow:0 12px 40px rgba(0,0,0,0.35);box-sizing:border-box;';

    var label = document.createElement('div');
    label.textContent = placeholder;
    label.style.cssText = 'font-size:15px;color:#666;margin-bottom:12px;';

    var input = document.createElement('input');
    input.id = 'kr-input';
    input.type = 'text';
    input.maxLength = maxLength > 0 ? maxLength : 8;
    input.autocomplete = 'off';
    input.autocapitalize = 'off';
    input.spellcheck = false;
    input.setAttribute('enterkeyhint', 'done');
    // iOS는 16px 미만이면 페이지를 확대해버린다.
    input.style.cssText =
      'width:100%;box-sizing:border-box;font-size:18px;padding:14px 16px;' +
      'border:1px solid #e0e0e0;border-radius:12px;outline:none;' +
      'background:#f7f7f7;color:#1a1a1a;';

    var row = document.createElement('div');
    row.style.cssText = 'display:flex;gap:10px;margin-top:14px;';

    var skip = document.createElement('button');
    skip.type = 'button';
    skip.textContent = '건너뛰기';
    skip.style.cssText =
      'flex:0 0 auto;font-size:16px;padding:14px 18px;border:0;border-radius:12px;' +
      'background:#eee;color:#555;cursor:pointer;';

    var send = document.createElement('button');
    send.type = 'button';
    send.textContent = '확인';
    send.style.cssText =
      'flex:1;font-size:17px;font-weight:600;padding:14px;border:0;border-radius:12px;' +
      'background:#FEE500;color:#1a1a1a;cursor:pointer;';

    var finish = function (value) {
      if (window.__krDone) return;
      var v = value || '';
      // macOS/iOS는 한글을 분해형(NFD)으로 넘기는 경우가 있다.
      // "한"이 ㅎ+ㅏ+ㄴ 세 코드포인트가 되면 TMP가 낱자로 그린다. 조합형으로 맞춘다.
      if (v.normalize) v = v.normalize('NFC');
      window.__krValue = v;
      window.__krDone = true;
    };

    send.addEventListener('click', function (e) { e.stopPropagation(); finish(input.value); });
    skip.addEventListener('click', function (e) { e.stopPropagation(); finish(''); });

    // 한글 조합 중의 Enter는 "글자 확정"이지 "전송"이 아니다.
    // isComposing을 확인하지 않으면 첫 글자를 치자마자 확정돼버린다.
    input.addEventListener('keydown', function (e) {
      e.stopPropagation();
      if (e.key === 'Enter' && !e.isComposing && e.keyCode !== 229) finish(input.value);
    });

    // Unity 캔버스가 터치/키 이벤트를 가로채지 못하게 오버레이에서 끊는다.
    ['touchstart', 'touchend', 'touchmove', 'pointerdown', 'pointerup',
     'mousedown', 'mouseup', 'keydown', 'keyup', 'keypress'].forEach(function (type) {
      backdrop.addEventListener(type, function (e) { e.stopPropagation(); }, true);
    });

    // 배경 아무 곳이나 탭해도 입력창이 열리게 한다.
    // 이 탭 자체가 사용자 제스처라서 모바일 키보드가 올라온다.
    var focusInput = function (e) {
      if (e) e.stopPropagation();
      try { input.focus({ preventScroll: true }); } catch (err) { input.focus(); }
    };
    backdrop.addEventListener('click', focusInput);
    card.addEventListener('click', function (e) { e.stopPropagation(); });
    input.addEventListener('click', function (e) { e.stopPropagation(); });

    // 소프트 키보드가 올라오면 실제로 보이는 영역이 줄어든다. 카드를 그 안에 유지한다.
    var fitViewport = function () {
      var vv = window.visualViewport;
      if (!vv) return;
      backdrop.style.height = vv.height + 'px';
      backdrop.style.top = vv.offsetTop + 'px';
    };
    if (window.visualViewport) {
      window.visualViewport.addEventListener('resize', fitViewport);
      window.visualViewport.addEventListener('scroll', fitViewport);
      window.__krFitViewport = fitViewport;
    }

    row.appendChild(skip);
    row.appendChild(send);
    card.appendChild(label);
    card.appendChild(input);
    card.appendChild(row);
    backdrop.appendChild(card);
    document.body.appendChild(backdrop);

    fitViewport();
    // 데스크톱에서는 이게 먹고, 모바일에서는 무시된다(탭하면 열림).
    setTimeout(focusInput, 60);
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
    if (window.visualViewport && window.__krFitViewport) {
      window.visualViewport.removeEventListener('resize', window.__krFitViewport);
      window.visualViewport.removeEventListener('scroll', window.__krFitViewport);
      window.__krFitViewport = null;
    }
    var backdrop = document.getElementById('kr-input-backdrop');
    if (backdrop && backdrop.parentNode) backdrop.parentNode.removeChild(backdrop);
    window.__krDone = false;
    window.__krValue = '';
  }
});
