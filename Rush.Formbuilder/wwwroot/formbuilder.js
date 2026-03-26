// ============================================================
// File: wwwroot/js/formbuilder.js
// JS Interop helpers for Dynamic Form Builder
// ============================================================

window.FormBuilder = {

    // Copy text to clipboard
    copyToClipboard: async (text) => {
        try {
            await navigator.clipboard.writeText(text);
            return true;
        } catch {
            // Fallback for older browsers
            const el = document.createElement('textarea');
            el.value = text;
            el.style.position = 'fixed';
            el.style.opacity = '0';
            document.body.appendChild(el);
            el.focus();
            el.select();
            document.execCommand('copy');
            document.body.removeChild(el);
            return true;
        }
    },

    // Download schema as JSON file
    downloadJson: (filename, jsonStr) => {
        const blob = new Blob([jsonStr], { type: 'application/json' });
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = filename;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
    },

    // Save to localStorage
    saveToStorage: (key, value) => {
        try { localStorage.setItem(key, value); return true; }
        catch { return false; }
    },

    // Load from localStorage
    loadFromStorage: (key) => {
        try { return localStorage.getItem(key); }
        catch { return null; }
    },

    // Remove from localStorage
    removeFromStorage: (key) => {
        try { localStorage.removeItem(key); return true; }
        catch { return false; }
    },

    // Scroll element into view
    scrollIntoView: (elementId) => {
        const el = document.getElementById(elementId);
        if (el) el.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
    },

    // Focus an element
    focusElement: (elementId) => {
        const el = document.getElementById(elementId);
        if (el) { el.focus(); el.select?.(); }
    }
};

// ============================================================
// Drag/Drop native helpers (supplemental to Blazor events)
// ============================================================
document.addEventListener('dragover', e => e.preventDefault());