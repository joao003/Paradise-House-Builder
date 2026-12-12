(function () {
    'use strict';

    const languageSelect = document.getElementById('langSelect');
    if (!languageSelect) {
        return;
    }

    languageSelect.addEventListener('change', function () {
        const culture = languageSelect.value;
        const returnUrl = window.location.pathname + window.location.search;
        window.location.href = `/Home/SetLanguage?culture=${encodeURIComponent(culture)}&returnUrl=${encodeURIComponent(returnUrl)}`;
    });

    const currencySelect = document.getElementById('currencySelect');
    if (currencySelect) {
        const savedCurrency = window.localStorage.getItem('preferredCurrency');
        if (savedCurrency && currencySelect.querySelector(`option[value="${savedCurrency}"]`)) {
            currencySelect.value = savedCurrency;
        }

        const currencySettings = {
            BRL: { locale: 'pt-BR', rate: 1 },
            USD: { locale: 'en-US', rate: 0.18 },
            EUR: { locale: 'de-DE', rate: 0.16 }
        };

        function updateDataPrices() {
            const setting = currencySettings[currencySelect.value] || currencySettings.BRL;
            document.querySelectorAll('[data-price]').forEach((element) => {
                const price = Number(element.dataset.price);
                if (!Number.isFinite(price)) {
                    return;
                }
                if (!element.dataset.currencySuffix) {
                    const match = element.textContent.trim().match(/(\/mês|\/month)$/i);
                    element.dataset.currencySuffix = match ? match[1] : '';
                }
                const formatter = new Intl.NumberFormat(setting.locale, {
                    style: 'currency',
                    currency: currencySelect.value
                });
                element.textContent = formatter.format(price * setting.rate) + element.dataset.currencySuffix;
            });
        }

        updateDataPrices();

        function updateCurrencyLabels() {
            const code = currencySelect.value;
            const labels = {
                BRL: 'R$',
                USD: 'US$',
                EUR: 'EUR'
            };
            const unitPriceLabel = document.getElementById('product-unit-price-label');
            if (unitPriceLabel) {
                const en = document.documentElement.lang === 'en';
                unitPriceLabel.textContent = en
                    ? `Unit price (${labels[code]}):`
                    : `Preço unitário (${labels[code]}):`;
            }

            const exportLink = document.getElementById('export-txt');
            if (exportLink) {
                const url = new URL(exportLink.href, window.location.origin);
                url.searchParams.set('currency', code);
                exportLink.href = url.toString();
            }
        }

        updateCurrencyLabels();

        currencySelect.addEventListener('change', function () {
            window.localStorage.setItem('preferredCurrency', currencySelect.value);
            updateDataPrices();
            updateCurrencyLabels();
            window.dispatchEvent(new CustomEvent('currencychange', {
                detail: { currency: currencySelect.value }
            }));
        });

        if (savedCurrency) {
            window.dispatchEvent(new CustomEvent('currencychange', {
                detail: { currency: savedCurrency }
            }));
        }
    }
})();
