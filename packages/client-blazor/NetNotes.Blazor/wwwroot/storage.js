window.netnotesStorage = (function () {
    function getStorage() {
        try {
            if (window.localStorage) {
                localStorage.setItem('__netnotes_test__', '1');
                localStorage.removeItem('__netnotes_test__');
                return localStorage;
            }
        } catch (e) {
        }
        try {
            return window.sessionStorage;
        } catch (e) {
            return null;
        }
    }

    return {
        set: function (key, value) {
            var storage = getStorage();
            if (storage) {
                storage.setItem(key, value);
            }
        },
        get: function (key) {
            var storage = getStorage();
            return storage ? storage.getItem(key) : null;
        },
        remove: function (key) {
            var storage = getStorage();
            if (storage) {
                storage.removeItem(key);
            }
        }
    };
})();
