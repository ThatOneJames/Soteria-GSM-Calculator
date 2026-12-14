const isLocal = location.hostname === 'localhost' || location.hostname === '127.0.0.1' || location.protocol === 'file:';
// Production traffic goes through a Cloudflare Worker (see cloudflare-worker/proxy.js)
// that proxies to the MonsterASP backend over plain HTTP server-side, since
// soteriagsmcalculator.runasp.net doesn't serve valid HTTPS yet. Switch this
// straight to https://soteriagsmcalculator.runasp.net once MonsterASP's SSL
// is working, and the Worker can be retired.
const API_BASE_URL = isLocal
  ? 'http://localhost:5024'
  : 'https://white-sunset-62db.deocampojamesfrancis31.workers.dev';

const form = document.getElementById('rate-form');
const errorEl = document.getElementById('form-error');

const peso = new Intl.NumberFormat('en-PH', {
  style: 'currency',
  currency: 'PHP',
});

const outputs = {
  deductible: document.getElementById('out-deductible'),
  odTheft: document.getElementById('out-odTheft'),
  tpBodily: document.getElementById('out-tpBodily'),
  tpProperty: document.getElementById('out-tpProperty'),
  personalAccident: document.getElementById('out-personalAccident'),
  basicPremium: document.getElementById('out-basicPremium'),
  docStamps: document.getElementById('out-docStamps'),
  vat: document.getElementById('out-vat'),
  lgt: document.getElementById('out-lgt'),
  rsa: document.getElementById('out-rsa'),
  grossPremium: document.getElementById('out-grossPremium'),
};

function renderBreakdown(data) {
  outputs.deductible.textContent = peso.format(data.deductible);
  outputs.odTheft.textContent = peso.format(data.ownDamageTheft);
  outputs.tpBodily.textContent = peso.format(data.thirdPartyBodilyInjury);
  outputs.tpProperty.textContent = peso.format(data.thirdPartyPropertyDamage);
  outputs.personalAccident.textContent = peso.format(data.personalAccident);
  outputs.basicPremium.textContent = peso.format(data.basicPremium);
  outputs.docStamps.textContent = peso.format(data.documentaryStamps);
  outputs.vat.textContent = peso.format(data.vat);
  outputs.lgt.textContent = peso.format(data.localGovernmentTax);
  outputs.rsa.textContent = peso.format(data.roadSideAssistance);
  outputs.grossPremium.textContent = peso.format(data.grossPremium);
}

function showError(message) {
  errorEl.textContent = message;
  errorEl.hidden = false;
}

function clearError() {
  errorEl.hidden = true;
  errorEl.textContent = '';
}

form.addEventListener('submit', async (event) => {
  event.preventDefault();
  clearError();

  const payload = {
    sumInsured: Number(form.sumInsured.value),
    vehicleClass: form.vehicleClass.value,
    bodyType: form.bodyType.value,
    topUpCommission: Number(form.topUpCommission.value),
  };

  try {
    const response = await fetch(`${API_BASE_URL}/api/premium/calculate`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload),
    });

    const data = await response.json();

    if (!response.ok) {
      throw new Error(data?.error || `Request failed (${response.status})`);
    }

    renderBreakdown(data);
  } catch (err) {
    showError(err.message || 'Could not calculate premium. Please try again.');
    console.error(err);
  }
});
