// Session 3: قواعد Validation إضافية في المتصفح
// لازم الملف ده يتحمّل بعد jquery.validate.unobtrusive وقبل ما الصفحة تخلص تحميل

// (1) Custom rule: رقم موبايل مصري — نفس Regex بتاع EgyptianPhoneAttribute
$.validator.addMethod("egphone", function (value, element) {
    if (this.optional(element)) return true;
    return /^01[0125]\d{8}$/.test(value.replace(/[\s-]/g, ""));
});
// data-val-egphone="..." → rule اسمها egphone
$.validator.unobtrusive.adapters.addBool("egphone");

// (2) خلّي number/range يقبلوا الأرقام العربي "١٢٠" زي الـ FlexibleDecimalModelBinder
const toLatin = v => (v ?? "").toString()
    .replace(/EGP|LE|ج\.م|جنيه/gi, "")
    .replace(/[٠-٩]/g, d => d.charCodeAt(0) - 0x0660)
    .replace(/[۰-۹]/g, d => d.charCodeAt(0) - 0x06F0)
    .replace(/٫/g, ".")
    .replace(/[,٬\s]/g, "");

["number", "range", "min", "max"].forEach(name => {
    const original = $.validator.methods[name];
    $.validator.methods[name] = function (value, element, param) {
        return original.call(this, toLatin(value), element, param);
    };
});
