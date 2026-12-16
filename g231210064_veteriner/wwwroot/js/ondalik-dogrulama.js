// jQuery Validation'ın sayı kontrolünü Türkçe biçime uyarlar.
// 250 veya 250,50 kabul edilir.
$.validator.methods.number = function (value, element) {
    return this.optional(element) || /^\d+(,\d{1,2})?$/.test(value);
};

// [Range] kontrolü için virgülü noktaya çevirip karşılaştırır.
$.validator.methods.range = function (value, element, param) {
    var sayi = parseFloat(value.replace(',', '.'));
    return this.optional(element) || (sayi >= param[0] && sayi <= param[1]);
};