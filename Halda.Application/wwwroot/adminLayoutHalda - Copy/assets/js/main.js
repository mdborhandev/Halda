/**
 * Main
 */

'use strict';

let menu, animate;

(function () {
  // Initialize menu
  //-----------------

  let layoutMenuEl = document.querySelectorAll('#layout-menu');
  layoutMenuEl.forEach(function (element) {
    menu = new Menu(element, {
      orientation: 'vertical',
      closeChildren: false
    });
    // Change parameter to true if you want scroll animation
    window.Helpers.scrollToActive((animate = false));
    window.Helpers.mainMenu = menu;
  });

    // Initialize menu togglers and bind click on each
    let menuToggler = document.querySelectorAll('.layout-menu-toggle');
    menuToggler.forEach(item => {
        item.addEventListener('click', event => {
            event.preventDefault();
            window.Helpers.toggleCollapsed();

            // Save the current collapsed state to localStorage
            const isCollapsed = window.Helpers.isCollapsed(); // Assuming `isCollapsed` returns the current state
            localStorage.setItem('menuCollapsed', isCollapsed ? 'true' : 'false');
        });
    });

    // Restore the menu state from localStorage on page load
    document.addEventListener('DOMContentLoaded', () => {
        const savedState = localStorage.getItem('menuCollapsed');
        if (savedState === 'true') {
            window.Helpers.setCollapsed(true); // Collapse menu if saved state is true
        } else if (savedState === 'false') {
            window.Helpers.setCollapsed(false); // Expand menu if saved state is false
        }
    });

    // Display menu toggle (layout-menu-toggle) on hover with delay
    let delay = function (elem, callback) {
        let timeout = null;
        elem.onmouseenter = function () {
            // Set timeout to be a timer which will invoke callback after 300ms (not for small screen)
            if (!Helpers.isSmallScreen()) {
                timeout = setTimeout(callback, 300);
            } else {
                timeout = setTimeout(callback, 0);
            }
        };

        elem.onmouseleave = function () {
            // Clear any timers set to timeout
            document.querySelector('.layout-menu-toggle').classList.remove('d-block');
            clearTimeout(timeout);
        };
    };

    if (document.getElementById('layout-menu')) {
        delay(document.getElementById('layout-menu'), function () {
            // not for small screen
            if (!Helpers.isSmallScreen()) {
                document.querySelector('.layout-menu-toggle').classList.add('d-block');
            }
        });
    }


  // Display in main menu when menu scrolls
  let menuInnerContainer = document.getElementsByClassName('menu-inner'),
    menuInnerShadow = document.getElementsByClassName('menu-inner-shadow')[0];
  if (menuInnerContainer.length > 0 && menuInnerShadow) {
    menuInnerContainer[0].addEventListener('ps-scroll-y', function () {
      if (this.querySelector('.ps__thumb-y').offsetTop) {
        menuInnerShadow.style.display = 'block';
      } else {
        menuInnerShadow.style.display = 'none';
      }
    });
  }

  // Init helpers & misc
  // --------------------

  // Init BS Tooltip
  //const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
  //tooltipTriggerList.map(function (tooltipTriggerEl) {
  //  return new bootstrap.Tooltip(tooltipTriggerEl);
  //});

  //// Accordion active class
  //const accordionActiveFunction = function (e) {
  //  if (e.type == 'show.bs.collapse' || e.type == 'show.bs.collapse') {
  //    e.target.closest('.accordion-item').classList.add('active');
  //  } else {
  //    e.target.closest('.accordion-item').classList.remove('active');
  //  }
  //};

  //const accordionTriggerList = [].slice.call(document.querySelectorAll('.accordion'));
  //const accordionList = accordionTriggerList.map(function (accordionTriggerEl) {
  //  accordionTriggerEl.addEventListener('show.bs.collapse', accordionActiveFunction);
  //  accordionTriggerEl.addEventListener('hide.bs.collapse', accordionActiveFunction);
  //});

  // Auto update layout based on screen size
  window.Helpers.setAutoUpdate(true);

  // Toggle Password Visibility
  window.Helpers.initPasswordToggle();

  // Speech To Text
  window.Helpers.initSpeechToText();

  // Manage menu expanded/collapsed with templateCustomizer & local storage
  //------------------------------------------------------------------

  // If current layout is horizontal OR current window screen is small (overlay menu) than return from here
  if (window.Helpers.isSmallScreen()) {
    return;
  }

  // If current layout is vertical and current window screen is > small

  // Auto update menu collapsed/expanded based on the themeConfig
  window.Helpers.setCollapsed(true, false);
})();

//(function () {
//    // Theme Switching
//    const themeToggler = document.querySelectorAll('[data-theme]');
//    const themeLinkCore = document.querySelector('.template-customizer-core-css'); // Core CSS
//    const themeLink = document.querySelector('.template-customizer-theme-css'); // Theme CSS

//    const darkThemePath = '~/adminLayoutHalda/assets/vendor/css/theme-default-dark.css';
//    const lightThemePath = '~/adminLayoutHalda/assets/vendor/css/theme-default.css';

//    // Initialize theme based on saved preference or default to light
//    const savedTheme = localStorage.getItem('theme') || 'light';
//    applyTheme(savedTheme);

//    themeToggler.forEach(item => {
//        item.addEventListener('click', () => {
//            const selectedTheme = item.getAttribute('data-theme');
//            applyTheme(selectedTheme);

//            // Save the theme selection in local storage
//            localStorage.setItem('theme', selectedTheme);
//        });
//    });

//    function applyTheme(theme) {
//        if (theme === 'dark') {
//            themeLink.setAttribute('href', darkThemePath);
//        } else {
//            themeLink.setAttribute('href', lightThemePath);
//        }

//        // Optionally toggle an icon or any UI indicator
//        document.body.classList.toggle('theme-dark', theme === 'dark');
//        document.body.classList.toggle('theme-light', theme === 'light');
//    }
//})();

