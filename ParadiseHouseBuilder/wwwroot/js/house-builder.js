(function () {
    'use strict';

    const form = document.getElementById('casa-form');
    const configElement = document.getElementById('house-builder-config');
    if (!form || !configElement) {
        return;
    }

    const config = JSON.parse(configElement.textContent);
    const pricing = config.pricing;
    const decimalSeparator = config.decimalSeparator || ',';
    const products = Array.isArray(config.products) ? config.products.slice() : [];

    const currencySettings = {
        BRL: { locale: 'pt-BR', rate: 1 },
        USD: { locale: 'en-US', rate: 0.18 },
        EUR: { locale: 'de-DE', rate: 0.16 }
    };

    let currencyCode = window.localStorage.getItem('preferredCurrency') || 'BRL';
    if (!currencySettings[currencyCode]) {
        currencyCode = 'BRL';
    }

    function getCurrency() {
        const setting = currencySettings[currencyCode];
        return new Intl.NumberFormat(setting.locale, { style: 'currency', currency: currencyCode });
    }

    function formatCurrency(price) {
        const setting = currencySettings[currencyCode];
        return getCurrency().format(price * setting.rate);
    }

    function convertSelectedCurrencyToBrl(price) {
        const setting = currencySettings[currencyCode];
        return roundMoney(setting.rate === 0 ? price : price / setting.rate);
    }
    const isEnglish = document.documentElement.lang === 'en';
    const text = {
        house: isEnglish ? 'House' : 'Casa',
        apartment: isEnglish ? 'Apartment' : 'Apartamento',
        purchase: isEnglish ? 'Purchase' : 'Compra',
        rent: isEnglish ? 'Rent' : 'Aluguel',
        monthlyRent: isEnglish ? 'Monthly rent:' : 'Aluguel mensal:',
        housePrice: isEnglish ? 'House price:' : 'Preço da Casa:',
        month: isEnglish ? '/month' : '/mês',
        empty: isEnglish ? 'No products added yet.' : 'Nenhum produto adicionado ainda.',
        remove: isEnglish ? 'Remove' : 'Remover',
        removeAria: isEnglish ? 'Remove' : 'Remover'
    };
    const placeLabels = isEnglish
        ? { quarto: 'Bedroom', banheiro: 'Bathroom', cozinha: 'Kitchen', sala: 'Living Room' }
        : { quarto: 'Quarto', banheiro: 'Banheiro', cozinha: 'Cozinha', sala: 'Sala' };

    const typeInput = document.getElementById('type');
    const bedroomsInput = document.getElementById('rooms');
    const bathroomsInput = document.getElementById('bathrooms');
    const parkingInput = document.getElementById('parking');
    const areaInput = document.getElementById('squarefeet');
    const numberInputs = [bedroomsInput, bathroomsInput, parkingInput, areaInput];
    const transactionInputs = form.querySelectorAll('input[name="House.TransactionType"]');

    const housePriceOutput = document.getElementById('house-price');
    const housePriceLabel = document.getElementById('house-price-label');
    const houseTypeOptions = Array.from(typeInput.options);
    const bedroomPriceOutput = document.getElementById('bedroom-price');
    const bathroomPriceOutput = document.getElementById('bathroom-price');
    const parkingPriceOutput = document.getElementById('parking-price');
    const areaPriceOutput = document.getElementById('area-price');
    const totalHint = document.getElementById('total-dica');
    const productsTotalOutput = document.getElementById('produtos-total');
    const totalPriceOutput = document.getElementById('price');

    const productsContainer = document.getElementById('produtos-container');
    const productForm = document.getElementById('produto-form');
    const productModal = document.getElementById('produto-dialog');

    function readNumber(input) {
        const min = input.min === '' ? -Infinity : Number(input.min);
        const max = input.max === '' ? Infinity : Number(input.max);
        const value = input.valueAsNumber;
        if (Number.isNaN(value)) {
            return Number.isFinite(min) ? min : 0;
        }
        return Math.min(Math.max(value, min), max);
    }

    function isRent() {
        const checked = form.querySelector('input[name="House.TransactionType"]:checked');
        return checked !== null && checked.value === 'aluguel';
    }

    function roundMoney(value) {
        return Math.round((value + Number.EPSILON) * 100) / 100;
    }

    function calculatePurchasePrice() {
        const typePricing = pricing[typeInput.value] || pricing.casa;
        return typePricing.basePrice
            + readNumber(areaInput) * typePricing.pricePerSquareMeter
            + readNumber(bedroomsInput) * pricing.pricePerBedroom
            + readNumber(bathroomsInput) * pricing.pricePerBathroom
            + readNumber(parkingInput) * pricing.pricePerParkingSpace;
    }

    function calculateHousePrice() {
        const purchasePrice = calculatePurchasePrice();
        return roundMoney(isRent() ? purchasePrice * pricing.rentMonthlyRate : purchasePrice);
    }

    function calculateProductsTotal() {
        return products.reduce((sum, product) => sum + product.price * product.stockQuantity, 0);
    }

    function formatUnitPrice(price) {
        return formatCurrency(price * (isRent() ? pricing.rentMonthlyRate : 1));
    }

    function updatePriceLabels() {
        const rent = isRent();
        const casaPrice = pricing.casa.basePrice;
        const apartmentPriceDifference = pricing.apartamento.basePrice - casaPrice;
        const rate = rent ? pricing.rentMonthlyRate : 1;
        const suffix = rent ? text.month : '';

        houseTypeOptions.find((option) => option.value === 'casa').textContent =
            `${text.house} (${formatCurrency(casaPrice * rate)}${suffix})`;
        houseTypeOptions.find((option) => option.value === 'apartamento').textContent =
            `${text.apartment} (+${formatCurrency(apartmentPriceDifference * rate)}${suffix})`;
        bedroomPriceOutput.textContent = formatUnitPrice(pricing.pricePerBedroom);
        bathroomPriceOutput.textContent = formatUnitPrice(pricing.pricePerBathroom);
        parkingPriceOutput.textContent = formatUnitPrice(pricing.pricePerParkingSpace);
        areaPriceOutput.textContent = formatUnitPrice(pricing.casa.pricePerSquareMeter);
    }

    function updatePrices() {
        updatePriceLabels();

        const housePrice = calculateHousePrice();
        const productsTotal = calculateProductsTotal();

        const rent = isRent();

        housePriceLabel.textContent = rent ? text.monthlyRent : text.housePrice;
        housePriceOutput.value = formatCurrency(housePrice) + (rent ? text.month : '');
        productsTotalOutput.textContent = formatCurrency(productsTotal);
        totalPriceOutput.value = formatCurrency(housePrice + productsTotal);
        totalHint.hidden = !rent;
    }

    function hiddenField(index, property, value) {
        const input = document.createElement('input');
        input.type = 'hidden';
        input.name = `House.Products[${index}].${property}`;
        input.value = value;
        return input;
    }

    function formatDecimalForServer(value) {
        return value.toFixed(2).replace('.', decimalSeparator);
    }

    function element(tag, className, text) {
        const el = document.createElement(tag);
        if (className) {
            el.className = className;
        }
        if (text !== undefined) {
            el.textContent = text;
        }
        return el;
    }

    function renderProducts() {
        productsContainer.replaceChildren();

        if (products.length === 0) {
            productsContainer.append(element('p', 'produtos-vazio', text.empty));
            return;
        }

        products.forEach((product, index) => {
            const item = element('div', 'produto-item');

            const info = element('div', 'produto-info');
            const header = element('div', 'produto-titulo');
            header.append(
                element('strong', null, product.name),
                element('span', 'badge produto-lugar', placeLabels[product.place] || product.place)
            );
            const subtotal = product.price * product.stockQuantity;
            info.append(
                header,
                element('div', 'produto-detalhe',
                    `${product.stockQuantity} × ${formatCurrency(product.price)} = ${formatCurrency(subtotal)}`)
            );
            if (product.description) {
                info.append(element('div', 'produto-descricao', product.description));
            }

            const removeButton = element('button', 'btn btn-sm btn-outline-light', text.remove);
            removeButton.type = 'button';
            removeButton.setAttribute('aria-label', `${text.removeAria} ${product.name}`);
            removeButton.addEventListener('click', () => {
                products.splice(index, 1);
                renderProducts();
                updatePrices();
            });

            item.append(
                info,
                removeButton,
                hiddenField(index, 'Name', product.name),
                hiddenField(index, 'Description', product.description || ''),
                hiddenField(index, 'Price', formatDecimalForServer(product.price)),
                hiddenField(index, 'StockQuantity', String(product.stockQuantity)),
                hiddenField(index, 'Place', product.place)
            );
            productsContainer.append(item);
        });
    }

    typeInput.addEventListener('change', updatePrices);
    transactionInputs.forEach((input) => input.addEventListener('change', updatePrices));
    numberInputs.forEach((input) => {
        input.addEventListener('input', updatePrices);
        input.addEventListener('change', () => {
            const value = readNumber(input);
            if (input.valueAsNumber !== value) {
                input.value = String(value);
            }
            updatePrices();
        });
    });

    productForm.addEventListener('submit', (event) => {
        event.preventDefault();

        products.push({
            name: productForm.elements['product-name'].value.trim(),
            description: productForm.elements['product-description'].value.trim(),
            price: convertSelectedCurrencyToBrl(productForm.elements['product-price'].valueAsNumber),
            stockQuantity: productForm.elements['product-quantity'].valueAsNumber,
            place: productForm.elements['product-place'].value
        });

        renderProducts();
        updatePrices();
        bootstrap.Modal.getOrCreateInstance(productModal).hide();
    });

    productModal.addEventListener('hidden.bs.modal', () => productForm.reset());

    window.addEventListener('currencychange', (event) => {
        currencyCode = event.detail.currency;
        renderProducts();
        updatePrices();
    });

    renderProducts();
    updatePrices();
})();
