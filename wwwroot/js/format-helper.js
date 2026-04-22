// Format helper functions for currency and numbers
window.FormatHelper = {
    // Format currency with Vietnamese locale
    formatCurrency: function(value) {
        if (value === null || value === undefined || value === '') return '0 ';
        return new Intl.NumberFormat('vi-VN').format(value) + ' ';
    },

    // Parse currency string back to number
    parseCurrency: function(value) {
        if (!value) return 0;
        // Remove all non-digit characters except decimal point
        return parseFloat(value.replace(/[^\d.-]/g, '')) || 0;
    },

    // Format number with thousands separator
    formatNumber: function(value) {
        if (value === null || value === undefined || value === '') return '0';
        return new Intl.NumberFormat('vi-VN').format(value);
    },

    // Auto-format currency input
    formatCurrencyInput: function(input) {
        input.addEventListener('input', function(e) {
            let value = e.target.value.replace(/[^\d.-]/g, '');
            let numValue = parseFloat(value) || 0;
            
            // Format while typing (but keep cursor position)
            let start = e.target.selectionStart;
            let formatted = FormatHelper.formatCurrency(numValue);
            
            e.target.value = formatted;
            
            // Restore cursor position (approximate)
            let newStart = formatted.length - (e.target.value.length - start);
            e.target.setSelectionRange(newStart, newStart);
        });

        input.addEventListener('blur', function(e) {
            let value = FormatHelper.parseCurrency(e.target.value);
            e.target.value = FormatHelper.formatCurrency(value);
        });

        input.addEventListener('focus', function(e) {
            let value = FormatHelper.parseCurrency(e.target.value);
            e.target.value = value.toString();
        });
    },

    // Initialize all currency inputs with auto-formatting
    initCurrencyInputs: function() {
        document.querySelectorAll('input[data-format="currency"]').forEach(function(input) {
            FormatHelper.formatCurrencyInput(input);
        });
    },

    // Format percentage
    formatPercentage: function(value) {
        if (value === null || value === undefined || value === '') return '0%';
        return new Intl.NumberFormat('vi-VN').format(value) + '%';
    },

    // Format quantity with unit conversion
    formatQuantity: function(quantity, conversionRatio, smallUnit, largeUnit) {
        if (conversionRatio <= 1) {
            return `${quantity} ${smallUnit}`;
        }

        let largeUnits = Math.floor(quantity / conversionRatio);
        let remainingSmallUnits = quantity % conversionRatio;

        if (largeUnits === 0) {
            return `${remainingSmallUnits} ${smallUnit}`;
        } else if (remainingSmallUnits === 0) {
            return `${largeUnits} ${largeUnit}`;
        } else {
            return `${largeUnits} ${largeUnit} + ${remainingSmallUnits} ${smallUnit}`;
        }
    }
};

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', function() {
    FormatHelper.initCurrencyInputs();
});
