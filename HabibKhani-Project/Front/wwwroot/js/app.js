window.masalehStorage = {
    get: function (key) {
        try {
            return window.localStorage.getItem(key);
        } catch (e) {
            return null;
        }
    },
    set: function (key, value) {
        try {
            window.localStorage.setItem(key, value);
        } catch (e) {
            console.warn("Unable to write to localStorage:", e);
        }
    },
    remove: function (key) {
        try {
            window.localStorage.removeItem(key);
        } catch (e) {
            console.warn("Unable to remove from localStorage:", e);
        }
    }
};

window.masalehUi = {
    printPage: function () {
        window.print();
    },
    scrollToTop: function () {
        window.scrollTo({ top: 0, behavior: "smooth" });
    }
};
