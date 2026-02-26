//window.allTabulators = [];
//const detectTables = new MutationObserver(() => {
//    document.querySelectorAll('.tabulator').forEach(el => {
//        if (!el._tabulatorAdded) {
//            if (el.__tabulator) {                 // Tabulator stores the instance here
//                window.allTabulators.push(el.__tabulator);
//                el._tabulatorAdded = true;        // mark collected
//            }
//        }
//    });
//});

//detectTables.observe(document.body, { childList: true, subtree: true });
//function redrawAllTabs() {
//    window.allTabulators.forEach(t => {
//        try { t.redraw(true); } catch (e) { }
//    });
//}

//let resizeTimer = null;
//function scheduleGlobalRedraw() {
//    clearTimeout(resizeTimer);
//    resizeTimer = setTimeout(redrawAllTabs, 30);
//}

//const colWatch = new MutationObserver(mutations => {
//    for (const m of mutations) {
//        // Column hide/show = style change on .tabulator-col
//        if (m.type === "attributes" &&
//            m.attributeName === "style" &&
//            m.target.classList.contains("tabulator-col")) {

//            scheduleGlobalRedraw();
//            break;
//        }
//    }
//});

//colWatch.observe(document.body, {
//    subtree: true,
//    attributes: true,
//    attributeFilter: ["style"]
//});
