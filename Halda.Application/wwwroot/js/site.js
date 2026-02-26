/*script code written by shahinur*/

/* code for toggle button fixed up*/
document.addEventListener('DOMContentLoaded', function () {
    const parentMenus = document.querySelectorAll('.menu-item'); // All parent menu items
    const submenuLinks = document.querySelectorAll('.menu-sub .menu-link'); // All submenu links

    // Clear all active/open states
    function clearActiveStates() {
        parentMenus.forEach(item => item.classList.remove('active', 'open')); // Remove classes from parent menus
        document.querySelectorAll('.menu-sub .menu-item').forEach(item => item.classList.remove('active')); // Remove from submenu items
    }

    // Set the active state based on the current URL
    function setActiveStateFromUrl() {
        const currentPath = window.location.pathname; // Get current page path
        let foundActive = false;

        submenuLinks.forEach(link => {
            if (link.getAttribute('href') === currentPath) {
                const submenuItem = link.closest('.menu-item'); // Submenu <li>
                const parentMenu = submenuItem.closest('ul.menu-sub').closest('.menu-item'); // Parent menu <li>

                // Set active states
                submenuItem.classList.add('active');
                if (parentMenu) {
                    parentMenu.classList.add('active', 'open');
                }

                foundActive = true;
            }
        });

        // If no match is found, remove all active states (clear defaults)
        if (!foundActive) {
            clearActiveStates();
        }
    }

    // Add click event listeners to submenu links
    submenuLinks.forEach(link => {
        link.addEventListener('click', function () {
            clearActiveStates(); // Clear all active states
        });
    });

    // Restore active states on page load
    clearActiveStates(); // Clear defaults
    setActiveStateFromUrl();
});




////theme change code
document.addEventListener("DOMContentLoaded", function () {
    // Check local storage for the saved theme
    const savedTheme = localStorage.getItem("theme");

    // If a saved theme is found, apply it; otherwise, default to "light"
    if (savedTheme) {
        setTheme(savedTheme);
    } else {
        setTheme("light"); // Default to light theme
    }
});

// Handle theme switcher clicks
document.querySelectorAll('.dropdown-item[data-theme]').forEach(function (item) {
    item.addEventListener('click', function () {
        const theme = this.getAttribute('data-theme');
        setTheme(theme);
    });
});

// Function to set the theme
function setTheme(theme) {
    // Get the theme links by their IDs
    const lightCore = document.getElementById('core-light');
    const lightTheme = document.getElementById('theme-light');
    const darkCore = document.getElementById('core-dark');
    const darkTheme = document.getElementById('theme-dark');
    const htmlTag = document.documentElement;  // Get the <html> element

    // Save the theme to local storage
    localStorage.setItem("theme", theme);

    // Switch to the selected theme
    if (theme === "dark") {
        // Disable light theme and enable dark theme
        if (lightCore) lightCore.disabled = true;
        if (lightTheme) lightTheme.disabled = true;
        if (darkCore) darkCore.disabled = false;
        if (darkTheme) darkTheme.disabled = false;

        // Change the <html> data-style to dark
        htmlTag.setAttribute('data-style', 'dark');
    } else {
        // Default to light theme: Disable dark theme and enable light theme
        if (lightCore) lightCore.disabled = false;
        if (lightTheme) lightTheme.disabled = false;
        if (darkCore) darkCore.disabled = true;
        if (darkTheme) darkTheme.disabled = true;

        // Change the <html> data-style to light
        htmlTag.setAttribute('data-style', 'light');
    }
}

//tabulator js

// tabulator tabulator-page-counter showing after tabulator-paginator


//document.addEventListener("DOMContentLoaded", function () {
//    const paginator = document.querySelector(".tabulator-paginator");
//    const pageCounter = document.querySelector(".tabulator-page-counter");

//    if (paginator && pageCounter) {
//        paginator.insertAdjacentElement("afterend", pageCounter);
//    }
//});


























/*  **************************All InterVIew Status Start ****************************  */

/*InterVIew Status  */
//function createProgressChart(percent) {
//    const ctx = document.getElementById('progressChart').getContext('2d');
//    const progressText = document.getElementById('progressText');
//    const data = {
//        datasets: [{
//            data: [percent, 100 - percent],
//            backgroundColor: ['#1CC880', '#e0e0e0'],
//            borderWidth: 0
//        }]
//    };

//    const options = {
//        responsive: true,
//        tooltips: { enabled: false },
//        hover: { mode: null },
//        plugins: {
//            tooltip: { enabled: false },
//        }
//    };

//    new Chart(ctx, {
//        type: 'pie',
//        data: data,
//        options: options
//    });

//    progressText.textContent = `${percent}%`;
//}

//// Example usage:
//createProgressChart(92);


/*InterVIew Status 1 */
//function createProgressChart1(percent) {
//    const ctx = document.getElementById('progressChart1').getContext('2d');
//    const progressText = document.getElementById('progressText1');
//    const data = {
//        datasets: [{
//            data: [percent, 100 - percent],
//            backgroundColor: ['#1CC880', '#e0e0e0'],
//            borderWidth: 0
//        }]
//    };

//    const options = {
//        responsive: true,
//        tooltips: { enabled: false },
//        hover: { mode: null },
//        plugins: {
//            tooltip: { enabled: false },
//        }
//    };

//    new Chart(ctx, {
//        type: 'pie',
//        data: data,
//        options: options
//    });

//    progressText1.textContent = `${percent}%`;
//}

//// Example usage:
//createProgressChart1(50);



/*InterVIew Status 2 */
//function createProgressChart2(percent) {
//    const ctx = document.getElementById('progressChart2').getContext('2d');
//    const progressText = document.getElementById('progressText2');
//    const data = {
//        datasets: [{
//            data: [percent, 100 - percent],
//            backgroundColor: ['#1CC880', '#e0e0e0'],
//            borderWidth: 0
//        }]
//    };

//    const options = {
//        responsive: true,
//        tooltips: { enabled: false },
//        hover: { mode: null },
//        plugins: {
//            tooltip: { enabled: false },
//        }
//    };

//    new Chart(ctx, {
//        type: 'pie',
//        data: data,
//        options: options
//    });

//    progressText2.textContent = `${percent}%`;
//}

//// Example usage:
//createProgressChart2(60);


/*InterVIew Status 3 */
//function createProgressChart3(percent) {
//    const ctx = document.getElementById('progressChart3').getContext('2d');
//    const progressText = document.getElementById('progressText3');
//    const data = {
//        datasets: [{
//            data: [percent, 100 - percent],
//            backgroundColor: ['#1CC880', '#e0e0e0'],
//            borderWidth: 0
//        }]
//    };

//    const options = {
//        responsive: true,
//        tooltips: { enabled: false },
//        hover: { mode: null },
//        plugins: {
//            tooltip: { enabled: false },
//        }
//    };

//    new Chart(ctx, {
//        type: 'pie',
//        data: data,
//        options: options
//    });

//    progressText3.textContent = `${percent}%`;
//}

//// Example usage:
//createProgressChart3(99);



/*script for active or deactive switch*/





/*javascript for alret animation*/





