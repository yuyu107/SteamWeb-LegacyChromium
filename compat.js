(function () {
    'use strict';
    const original = Element.prototype.matches;
    try { original.call(document.createElement('div'), ':dir(rtl)'); return; } catch (e) { if (e.name !== 'SyntaxError') throw e; }
    Element.prototype.matches = function (selector) {
        if (typeof selector === 'string') {
            const match = selector.trim().match(/^:dir\((rtl|ltr)\)$/i);
            if (match) return getComputedStyle(this).direction === match[1].toLowerCase();
        }
        return original.apply(this, arguments);
    };
    console.log('[SteamWebCompat] Direction fix installed. v0.1.0');
})();
