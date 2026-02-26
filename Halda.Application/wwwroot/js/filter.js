/**
 * Universal Tag-Based Filter for Tabulator Tables
 * Supports both singleton and multiple instances via configuration
 */
class TabulatorTagFilter {
    /**
     * Initialize the filter
     * @param {Tabulator} table - The Tabulator instance to filter
     * @param {Object} options - Configuration options
     * @param {string} options.containerSelector - CSS selector for the filter container
     * @param {boolean} options.useRemoteFiltering - Whether to use remote filtering
     * @param {Function} options.onFilterApplied - Callback when filters are applied
     * @param {Array} options.excludeColumns - Array of column fields to exclude from suggestions
     * @param {boolean} options.singletonMode - Whether to use singleton mode (default: false)
     */
    constructor(table, options = {}) {
        // Default options
        this.options = Object.assign({
            containerSelector: '.filter-container',
            useRemoteFiltering: true,
            onFilterApplied: null,
            excludeColumns: [],
            singletonMode: false, // Default to multiple instances
            singletonKey: null // Optional key for singleton mode
        }, options);

        // Determine singleton key
        const singletonKey = this.options.singletonKey || 
                           this.options.containerSelector || 
                           'default';

        // Singleton mode handling
        if (this.options.singletonMode) {
            // Initialize singleton registry if it doesn't exist
            if (!window.tabulatorFilterSingletons) {
                window.tabulatorFilterSingletons = {};
            }
            
            // Return existing singleton if it exists
            if (window.tabulatorFilterSingletons[singletonKey]) {
                console.log(`Returning existing singleton for key: ${singletonKey}`);
                return window.tabulatorFilterSingletons[singletonKey];
            }
            
            // Store this instance as singleton
            window.tabulatorFilterSingletons[singletonKey] = this;
            console.log(`Created new singleton for key: ${singletonKey}`);
        }

        // Core properties
        this.table = table;
        this.tags = new Map();
        this.fieldMappings = {};
        this.currentFilters = {};
        this.currentSearchTerm = '';
        this.activeSuggestion = -1;

        // Initialize the filter
        this.initialize();
    }

    /**
     * Initialize the filter
     */
    initialize() {
        // Check if UI already exists
        const existingUI = document.querySelector(`${this.options.containerSelector} .tag-search-container`);
        if (!existingUI) {
            this.generateFieldMappings();
            this.createFilterUI();
            this.setupEventListeners();
        } else {
            // If UI exists, just update mappings and render tags
            this.generateFieldMappings();
            this.renderTags();
        }
    }

    /**
     * Generate field mappings dynamically from Tabulator columns
     */
    generateFieldMappings() {
        const columns = this.table.getColumnDefinitions();
        this.fieldMappings = {};

        columns.forEach(column => {
            if (column.field && column.title && !this.options.excludeColumns.includes(column.field)) {
                const key = `${column.title}:`.toLowerCase();
                this.fieldMappings[key] = {
                    display: column.title,  // For displaying in tags
                    field: column.field     // For filtering
                };
            }
        });
        return this.fieldMappings;
    }

    /**
     * Create the filter UI
     */
    createFilterUI() {
        const filterContainer = document.querySelector(this.options.containerSelector);
        if (!filterContainer) {
            console.error(`Filter container not found: ${this.options.containerSelector}`);
            return;
        }

        // Wrap the input in a div instead of a form to prevent form submission
        filterContainer.innerHTML = `
            <div class="tag-search-container">
                <div class="tag-display">
                    <div class="tags-wrapper"></div>
                    <input type="text" class="tag-input" placeholder="Filter">
                    <i class="hgi hgi-stroke hgi-filter fs-5"></i>
                </div>
                <div class="suggestions-dropdown" style="display: none;"></div>
            </div>`;

        this.setupStyles();
    }

    /**
     * Set up CSS styles for the filter
     */
    setupStyles() {
        // Only add styles if they don't already exist
        if (!document.getElementById('tabulator-tag-filter-styles')) {
            const style = document.createElement('style');
            style.id = 'tabulator-tag-filter-styles';
            style.textContent = `
                .tag-search-container {
                    width: 100%;
                    position: relative;
                    font-family: 'AirbnbCereal', Arial, sans-serif !important;
                }
                .tag-display {
                    border-radius: 8px;
                    border: 0.56px solid #D4D4D4;
                    box-shadow: 0px 1px 2px 0px rgba(16, 24, 40, 0.05);
                    padding: 8px;
                    min-height: 40px;
                    display: flex;
                    flex-wrap: wrap;
                    gap: 8px;
                    align-items: center;
                    font-family: 'AirbnbCereal', Arial, sans-serif !important;
                }
                .tags-wrapper {
                    display: flex;
                    flex-wrap: wrap;
                    gap: 8px;
                }
                .tag-input {
                    border: none;
                    outline: none;
                    flex-grow: 1;
                    min-width: 200px;
                    font-size: 14px;
                    font-family: 'AirbnbCereal', Arial, sans-serif !important;
                    background-color: transparent;
                }
                .tag {
                    background-color: #F3F4F6;
                    border-radius: 4px;
                    padding: 4px 8px;
                    display: flex;
                    align-items: center;
                    gap: 6px;
                    font-size: 13px;
                }
                .tag.field {
                    background-color: #E5E3E3;
                }
                .remove-tag {
                    cursor: pointer;
                    font-weight: bold;
                    color: #666;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                }
                .suggestions-dropdown {
                    position: absolute;
                    top: 100%;
                    left: 0;
                    right: 0;
                    background: #FFF !important;
                    border: 1px solid #E5E3E3;
                    border-radius: 4px;
                    margin-top: 4px;
                    box-shadow: 0 2px 4px rgba(0,0,0,0.1);
                    z-index: 1000;
                    max-height: 300px;
                    overflow-y: auto;
                }
                .suggestion-item {
                    padding: 8px 12px;
                    cursor: pointer;
                    transition: background-color 0.2s ease;
                }
                .suggestion-item:hover {
                    background-color: #F3F4F6;
                }
                .highlighted {
                    background-color: #E5E3E3;
                }
                .tag-group-title {
                    padding: 8px 12px;
                    font-weight: bold;
                    background-color: #f8f9fa;
                    font-size: 12px;
                    color: #666;
                }
            `;
            document.head.appendChild(style);
        }
    }

    /**
     * Set up event listeners for the filter
     */
    setupEventListeners() {
        const input = document.querySelector(`${this.options.containerSelector} .tag-input`);
        const suggestionsDropdown = document.querySelector(`${this.options.containerSelector} .suggestions-dropdown`);

        if (!input || !suggestionsDropdown) {
            console.error('Input or dropdown elements not found!');
            return;
        }

        // Bind method to instance to ensure 'this' refers to the class instance
        this.processInput = this.processInput.bind(this);
        this.removeTag = this.removeTag.bind(this);

        // Enhanced Enter key handling
        input.addEventListener('keydown', async (e) => {
            if (e.key === 'Enter') {
                e.preventDefault();
                e.stopPropagation(); // Prevent any parent form submission

                const value = input.value.trim();
                if (value) {
                    await this.processInput(value);
                    input.value = '';
                    suggestionsDropdown.style.display = 'none';
                }
            } else if (e.key === 'Backspace' && input.value === '') {
                const tagsWrapper = input.closest('.tag-display').querySelector('.tags-wrapper');
                const lastTag = tagsWrapper.lastElementChild;
                if (lastTag) {
                    const tagKey = lastTag.getAttribute('data-key');
                    if (tagKey) {
                        this.removeTag(tagKey);
                    }
                }
            } else if (e.key === 'ArrowDown' || e.key === 'ArrowUp') {
                this.handleKeyboardNavigation(e);
            } else if (e.key === 'Escape') {
                suggestionsDropdown.style.display = 'none';
                this.activeSuggestion = -1;
            }
        });

        // Show field suggestions as user types
        input.addEventListener('input', async () => {
            const currentValue = input.value.trim();
            await this.showSuggestionsForInput(currentValue);
        });

        // Focus on input when clicking on the tag display
        const tagDisplay = input.closest('.tag-display');
        tagDisplay.addEventListener('click', (e) => {
            if (e.target === tagDisplay || e.target.classList.contains('tags-wrapper')) {
                input.focus();
            }
        });

        // Close suggestions on click outside
        document.addEventListener('click', (e) => {
            if (!suggestionsDropdown.contains(e.target) && e.target !== input) {
                suggestionsDropdown.style.display = 'none';
                this.activeSuggestion = -1;
            }
        });

        // Prevent form submission if this is within a form
        const parentForm = input.closest('form');
        if (parentForm) {
            parentForm.addEventListener('submit', (e) => {
                console.log('Preventing form submission');
                e.preventDefault();
                e.stopPropagation();
                return false;
            });
        }
    }

    /**
     * Show suggestions based on the current input
     * @param {string} inputValue - The current input value
     */
    async showSuggestionsForInput(inputValue) {
        const colonIndex = inputValue.indexOf(':');
        const suggestionsDropdown = document.querySelector(`${this.options.containerSelector} .suggestions-dropdown`);

        if (colonIndex > -1) {
            // If input contains a colon, show value suggestions for the selected field
            const fieldName = inputValue.substring(0, colonIndex).trim();
            const valuePrefix = inputValue.substring(colonIndex + 1).trim();

            // Find the field in our mappings
            const fieldKey = fieldName.toLowerCase() + ':';
            const mapping = this.fieldMappings[fieldKey];

            if (mapping) {
                await this.showValueSuggestions(mapping.field, valuePrefix);
            } else {
                suggestionsDropdown.style.display = 'none';
            }
        } else {
            // Show field suggestions
            const suggestions = this.getFieldSuggestions(inputValue);
            this.showSuggestions(suggestions, 'field');
        }
    }

    /**
     * Get field suggestions based on input
     * @param {string} input - The current input
     * @returns {Array} List of field suggestions
     */
    getFieldSuggestions(input) {
        if (!input) return Object.keys(this.fieldMappings).map(key => {
            return {
                text: key.slice(0, -1), // Remove the colon
                display: this.fieldMappings[key].display
            };
        });

        input = input.toLowerCase();
        return Object.keys(this.fieldMappings)
            .filter(key => key.toLowerCase().includes(input) ||
                this.fieldMappings[key].display.toLowerCase().includes(input))
            .map(key => {
                return {
                    text: key.slice(0, -1), // Remove the colon
                    display: this.fieldMappings[key].display
                };
            });
    }

    /**
     * Show value suggestions for a specific field
     * @param {string} field - The field to get suggestions for
     * @param {string} prefix - The prefix to filter values by
     */
    async showValueSuggestions(field, prefix) {
        console.log('Fetching suggestions for:', field, 'with prefix:', prefix);
        try {
            const uniqueValues = await this.getUniqueValuesForField(field, prefix);
            console.log('Suggestions found:', uniqueValues);
            this.showSuggestions(uniqueValues, 'value');
        } catch (error) {
            console.error('Error showing value suggestions:', error);
        }
    }

    /**
     * Get unique values for a field from current table data
     * @param {string} field - The field to get values for
     * @param {string} prefix - The prefix to filter values by
     * @returns {Array} List of unique values
     */
    async getUniqueValuesForField(field, prefix) {
        let uniqueValues = new Set();

        const isRemote = this.table.options.ajaxURL || this.table.options.ajaxURLGenerator;

        if (isRemote) {
            try {
                const url = this.table.options.ajaxURL;
                const params = {
                    size: 10000,
                    page: 1,
                    ...this.table.options.ajaxParams
                };

                // IMPORTANT: Remove filter params but keep required params like appraisalCycleId
                delete params.filterData;
                delete params.searchquery;

                const response = await fetch(`${url}?${new URLSearchParams(params)}`);
                const result = await response.json();

                const data = result.data || result;

                // Extract unique values for the specific field
                data.forEach(row => {
                    // Convert field name to match DTO property names (PascalCase)
                    const fieldValue = row[field] || row[field.charAt(0).toUpperCase() + field.slice(1)] ||
                        row[field.toLowerCase()] || row[field.toUpperCase()];

                    if (fieldValue && fieldValue !== 'N/A' &&
                        (!prefix || fieldValue.toString().toLowerCase().includes(prefix.toLowerCase()))) {
                        uniqueValues.add(fieldValue.toString());
                    }
                });
            } catch (error) {
                console.error('Error fetching suggestions:', error);
                return [];
            }
        } else {
            // Local data handling
            const tableData = this.table.getData(true);
            tableData.forEach(row => {
                if (row[field] && row[field] !== 'N/A' &&
                    (!prefix || row[field].toString().toLowerCase().includes(prefix.toLowerCase()))) {
                    uniqueValues.add(row[field].toString());
                }
            });
        }

        return Array.from(uniqueValues)
            .filter(value => value && value.trim() !== '')
            .sort()
            .slice(0, 50) // Limit to 50 suggestions for performance
            .map(value => ({ text: value, display: value }));
    }

    /**
     * Show suggestions in the dropdown
     * @param {Array} suggestions - List of suggestions
     * @param {string} type - Type of suggestions ('field' or 'value')
     */
    showSuggestions(suggestions, type) {
        const dropdown = document.querySelector(`${this.options.containerSelector} .suggestions-dropdown`);
        dropdown.innerHTML = '';
        this.activeSuggestion = -1;

        if (suggestions.length === 0) {
            dropdown.style.display = 'none';
            return;
        }

        // Add header
        const header = document.createElement('div');
        header.className = 'tag-group-title';
        header.textContent = type === 'field' ? 'Fields' : 'Values';
        dropdown.appendChild(header);

        // Add suggestions
        suggestions.forEach((suggestion, index) => {
            const item = document.createElement('div');
            item.className = 'suggestion-item';
            item.setAttribute('data-index', index);

            if (type === 'field') {
                item.textContent = `${suggestion.display}:`;
                item.addEventListener('click', (e) => {
                    e.preventDefault();
                    document.querySelector(`${this.options.containerSelector} .tag-input`).value = `${suggestion.display}: `;
                    dropdown.style.display = 'none';
                    // Focus back on input
                    document.querySelector(`${this.options.containerSelector} .tag-input`).focus();
                });
            } else {
                item.textContent = suggestion.display;
                item.addEventListener('click', (e) => {
                    e.preventDefault();
                    e.stopPropagation();

                    // Get the current input to extract the field part
                    const currentInput = document.querySelector(`${this.options.containerSelector} .tag-input`).value;
                    const colonIndex = currentInput.indexOf(':');
                    const fieldPart = currentInput.substring(0, colonIndex + 1).trim();

                    // Process the tag
                    this.processInput(`${fieldPart} ${suggestion.text}`);
                    document.querySelector(`${this.options.containerSelector} .tag-input`).value = '';
                    dropdown.style.display = 'none';
                });
            }

            dropdown.appendChild(item);
        });

        dropdown.style.display = 'block';
    }

    /**
     * Handle keyboard navigation of suggestions
     * @param {Event} e - The keyboard event
     */
    handleKeyboardNavigation(e) {
        const dropdown = document.querySelector(`${this.options.containerSelector} .suggestions-dropdown`);
        if (dropdown.style.display === 'none') return;

        const items = dropdown.querySelectorAll('.suggestion-item');
        if (items.length === 0) return;

        if (e.key === 'ArrowDown') {
            e.preventDefault();
            this.activeSuggestion = Math.min(this.activeSuggestion + 1, items.length - 1);
            this.highlightItem(items[this.activeSuggestion]);
        } else if (e.key === 'ArrowUp') {
            e.preventDefault();
            this.activeSuggestion = Math.max(this.activeSuggestion - 1, 0);
            this.highlightItem(items[this.activeSuggestion]);
        } else if (e.key === 'Enter' && this.activeSuggestion >= 0) {
            e.preventDefault();
            items[this.activeSuggestion].click();
        }
    }

    /**
     * Highlight a suggestion item
     * @param {Element} item - The item to highlight
     */
    highlightItem(item) {
        const items = document.querySelectorAll(`${this.options.containerSelector} .suggestion-item`);
        items.forEach(i => i.classList.remove('highlighted'));
        if (item) {
            item.classList.add('highlighted');
            // Scroll item into view if needed
            const dropdown = item.closest('.suggestions-dropdown');
            const itemTop = item.offsetTop;
            const itemBottom = itemTop + item.offsetHeight;

            if (itemBottom > dropdown.scrollTop + dropdown.clientHeight) {
                dropdown.scrollTop = itemBottom - dropdown.clientHeight;
            } else if (itemTop < dropdown.scrollTop) {
                dropdown.scrollTop = itemTop;
            }
        }
    }

    /**
     * Process input value into a filter tag
     * @param {string} value - The input value
     */
    processInput(value) {
        console.log('Processing input:', value);
        const colonIndex = value.indexOf(':');

        let fieldDisplay = 'Search';
        let field = 'search';
        let searchValue = value;

        if (colonIndex > -1) {
            fieldDisplay = value.substring(0, colonIndex).trim();
            searchValue = value.substring(colonIndex + 1).trim();

            // Find the correct field mapping - check both by field key and display name
            const fieldKey = `${fieldDisplay.toLowerCase()}:`;

            // Check direct match on key first
            if (this.fieldMappings[fieldKey]) {
                field = this.fieldMappings[fieldKey].field;
                fieldDisplay = this.fieldMappings[fieldKey].display;
            } else {
                // Check if it matches any display name
                for (const key in this.fieldMappings) {
                    if (this.fieldMappings[key].display.toLowerCase() === fieldDisplay.toLowerCase()) {
                        field = this.fieldMappings[key].field;
                        fieldDisplay = this.fieldMappings[key].display;
                        break;
                    }
                }
            }
        }

        // Only add the tag if the searchValue is not empty
        if (searchValue.trim()) {
            const tagKey = `${field}:${searchValue}`.toLowerCase();

            // Add debug logging
            console.log('Creating tag with key:', tagKey, { field, fieldDisplay, value: searchValue });

            // Check if this tag already exists
            if (!this.tags.has(tagKey)) {
                this.tags.set(tagKey, { field, fieldDisplay, value: searchValue });
                this.renderTags();
                this.applyFilters();
            }
        }
    }

    /**
     * Remove a tag by key
     * @param {string} tagKey - Key of the tag to remove
     */
    removeTag(tagKey) {
        if (this.tags.has(tagKey)) {
            this.tags.delete(tagKey);
            this.renderTags();
            this.applyFilters();
        }
    }

    /**
     * Clear all tags
     */
    clearAllTags() {
        this.tags.clear();
        this.renderTags();
        this.applyFilters();
    }

    /**
     * Render tags in the UI
     */
    renderTags() {
        const tagsWrapper = document.querySelector(`${this.options.containerSelector} .tags-wrapper`);
        if (!tagsWrapper) {
            console.error('Tags wrapper not found!');
            return;
        }

        console.log('Rendering tags, count:', this.tags.size);

        // Clear existing tags first
        tagsWrapper.innerHTML = '';

        // Create and append each tag
        this.tags.forEach((tag, tagKey) => {
            console.log('Rendering tag:', tagKey, tag);

            const tagElement = document.createElement('div');
            tagElement.className = tag.field !== 'search' ? 'tag field' : 'tag';
            tagElement.setAttribute('data-key', tagKey);

            const displayField = tag.fieldDisplay || tag.field;

            tagElement.innerHTML = `
                <span>${tag.field !== 'search' ? `${displayField}: ` : ''}${tag.value}</span>
                <span class="remove-tag">×</span>
            `;

            // Add event listener for tag removal
            const removeBtn = tagElement.querySelector('.remove-tag');
            if (removeBtn) {
                removeBtn.addEventListener('click', (e) => {
                    e.stopPropagation();
                    this.removeTag(tagKey);
                });
            }

            tagsWrapper.appendChild(tagElement);
        });

        // Debug output
        console.log('Rendered tags:', Array.from(this.tags.entries()));
    }

    /**
     * Apply current filters to the table
     */
    applyFilters() {
        // Check if we have tags to apply
        console.log('Applying filters with tags:', this.tags.size);

        const filters = {};
        const searchTerms = [];

        this.tags.forEach(tag => {
            if (tag.field === 'search') {
                searchTerms.push(tag.value);
            } else {
                if (!filters[tag.field]) {
                    filters[tag.field] = {
                        Values: [],
                        Operator: "Or"
                    };
                }
                filters[tag.field].Values.push(tag.value);
            }
        });

        // Store the current filters for reference
        this.currentFilters = filters;
        this.currentSearchTerm = searchTerms.join(' ');

        console.log('Filters being sent:', {
            searchquery: this.currentSearchTerm,
            filterData: Object.keys(filters).length > 0 ? JSON.stringify(filters) : null
        });

        if (this.options.useRemoteFiltering) {
            // Remote filtering (server-side)
            this.table.setData(null, {
                searchquery: this.currentSearchTerm,
                filterData: Object.keys(filters).length > 0 ? JSON.stringify(filters) : null,
                page: 1
            });
        } else {
            // Local filtering (client-side)
            this.applyLocalFilters();
        }

        // Execute callback if provided
        if (typeof this.options.onFilterApplied === 'function') {
            this.options.onFilterApplied(this.currentSearchTerm, this.currentFilters);
        }
    }

    /**
     * Apply filters locally (for client-side filtering)
     */
    applyLocalFilters() {
        this.table.clearFilter();

        // Apply search filter if any
        if (this.currentSearchTerm) {
            this.table.setFilter(this.customSearchFilter.bind(this));
        }

        // Apply field filters
        Object.entries(this.currentFilters).forEach(([field, filterConfig]) => {
            const values = filterConfig.Values;
            if (values.length > 0) {
                this.table.addFilter(field, 'in', values);
            }
        });
    }

    /**
     * Custom search filter function for client-side filtering
     * @param {Object} data - The row data
     * @returns {boolean} Whether the row matches the search
     */
    customSearchFilter(data) {
        if (!this.currentSearchTerm) return true;

        const searchTerm = this.currentSearchTerm.toLowerCase();

        // Check all fields in the row for a match
        return Object.entries(data).some(([key, value]) => {
            if (value === null || value === undefined) return false;
            return value.toString().toLowerCase().includes(searchTerm);
        });
    }

    /**
     * Set initial filter values (useful for restoring saved filters)
     * @param {Array} tagsArray - Array of tag objects to set
     */
    setTags(tagsArray) {
        if (Array.isArray(tagsArray)) {
            this.tags.clear();
            tagsArray.forEach(tag => {
                const tagKey = `${tag.field}:${tag.value}`.toLowerCase();
                this.tags.set(tagKey, tag);
            });
            this.renderTags();
            this.applyFilters();
        }
    }

    /**
     * Get current tags
     * @returns {Array} Current tags
     */
    getTags() {
        return Array.from(this.tags.values());
    }

    /**
     * Destroy the filter instance
     */
    destroy() {
        // Remove from singleton registry if in singleton mode
        if (this.options.singletonMode && window.tabulatorFilterSingletons) {
            const key = this.options.singletonKey || this.options.containerSelector || 'default';
            delete window.tabulatorFilterSingletons[key];
        }

        // Clean up DOM elements
        const container = document.querySelector(this.options.containerSelector);
        if (container) {
            container.innerHTML = '';
        }

        // Clear references
        this.tags.clear();
        this.table = null;
    }

    /**
     * Static method to get singleton instance by key
     * @param {string} key - The singleton key
     * @returns {TabulatorTagFilter|null} The singleton instance or null
     */
    static getSingleton(key = 'default') {
        if (window.tabulatorFilterSingletons && window.tabulatorFilterSingletons[key]) {
            return window.tabulatorFilterSingletons[key];
        }
        return null;
    }

    /**
     * Static method to destroy all singleton instances
     */
    static destroyAllSingletons() {
        if (window.tabulatorFilterSingletons) {
            Object.keys(window.tabulatorFilterSingletons).forEach(key => {
                const instance = window.tabulatorFilterSingletons[key];
                if (instance && typeof instance.destroy === 'function') {
                    instance.destroy();
                }
            });
            window.tabulatorFilterSingletons = {};
        }
    }
}