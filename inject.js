(function () {
    function inject() {
        const root = document.documentElement;
        if (!root) return false;
        const script = document.createElement('script');
        script.src = chrome.runtime.getURL('compat.js');
        script.async = false;
        script.onload = function () { console.info('[SteamWebCompat] Page script loaded.'); script.remove(); };
        script.onerror = function () { console.error('[SteamWebCompat] Page injection failed (check CSP).'); script.remove(); };
        root.prepend(script);
        return true;
    }
    if (!inject()) {
        const observer = new MutationObserver(function () { if (inject()) observer.disconnect(); });
        observer.observe(document, {childList:true, subtree:true});
    }
})();
