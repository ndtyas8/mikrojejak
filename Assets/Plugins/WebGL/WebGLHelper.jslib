mergeInto(LibraryManager.library, {
    MikroJejak_ReloadPage: function () {
        window.location.reload();
    },
    MikroJejak_IsMobile: function () {
        try {
            var coarse = window.matchMedia && window.matchMedia("(pointer: coarse)").matches;
            var ua = /Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini/i.test(navigator.userAgent || "");
            return (coarse || ua || (navigator.maxTouchPoints && navigator.maxTouchPoints > 1)) ? 1 : 0;
        } catch (e) {
            return 0;
        }
    }
});
