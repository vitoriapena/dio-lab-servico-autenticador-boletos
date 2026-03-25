const BASE_URL = 'http://localhost:7073/api';

// ---------- TABS ----------
function switchTab(name) {
  document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
  document.querySelectorAll('.panel').forEach(p => p.classList.remove('active'));
  document.getElementById('tab-' + name).classList.add('active');
  document.getElementById('panel-' + name).classList.add('active');
}

// ---------- HELPERS ----------
function setLoading(btnId, loading) {
  const btn = document.getElementById(btnId);
  loading ? btn.classList.add('loading') : btn.classList.remove('loading');
  btn.disabled = loading;
}

function showAlert(id, msg) {
  const el = document.getElementById(id);
  el.textContent = msg;
  el.className = 'alert error';
}

function clearAlert(id) {
  document.getElementById(id).className = 'alert';
}

function showResult(id) {
  document.getElementById(id).classList.add('visible');
}

// ---------- BARCODE GENERATE ----------
async function gerarBarcode(e) {
  e.preventDefault();
  clearAlert('alert-barcode');
  setLoading('btn-barcode', true);

  const payload = {
    dataVencimento: document.getElementById('bc-vencimento').value,
    valor: parseFloat(document.getElementById('bc-valor').value)
  };

  try {
    const res = await fetch(`${BASE_URL}/barcode-generate`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });

    if (!res.ok) throw new Error(`Erro HTTP ${res.status}`);
    const data = await res.json();

    document.getElementById('barcode-img').src = `data:image/png;base64,${data.imagemBase64}`;
    document.getElementById('barcode-text').textContent = data.barcode;

    const preview = { barcode: data.barcode, imagemBase64: data.imagemBase64.substring(0, 60) + '...' };
    document.getElementById('barcode-json').textContent = JSON.stringify(preview, null, 2);

    showResult('result-barcode');
  } catch (err) {
    showAlert('alert-barcode', 'Erro ao conectar com a API: ' + err.message);
  } finally {
    setLoading('btn-barcode', false);
  }
}

// ---------- GERAR BOLETO ----------
async function gerarBoleto(e) {
  e.preventDefault();
  clearAlert('alert-boleto');
  setLoading('btn-boleto', true);

  const payload = {
    pagador: document.getElementById('b-pagador').value,
    valor: parseFloat(document.getElementById('b-valor').value),
    dataVencimento: document.getElementById('b-vencimento').value
  };

  try {
    const res = await fetch(`${BASE_URL}/GeradorBoleto`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });

    if (!res.ok) throw new Error(`Erro HTTP ${res.status}`);
    const data = await res.json();
    document.getElementById('boleto-json').textContent = JSON.stringify(data, null, 2);
    showResult('result-boleto');
  } catch (err) {
    showAlert('alert-boleto', 'Erro ao conectar com a API: ' + err.message);
  } finally {
    setLoading('btn-boleto', false);
  }
}

// ---------- VALIDAR BOLETO ----------
async function validarBoleto(e) {
  e.preventDefault();
  clearAlert('alert-validar');
  setLoading('btn-validar', true);

  const payload = { codigoBarras: document.getElementById('v-codigo').value };

  try {
    const res = await fetch(`${BASE_URL}/ValidarBoleto`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });

    if (!res.ok) throw new Error(`Erro HTTP ${res.status}`);
    const data = await res.json();

    const badge = document.getElementById('validar-badge');
    const cls   = data.valido ? 'status-badge valid' : 'status-badge invalid';
    const label = data.valido ? 'Boleto valido' : 'Boleto invalido';
    badge.innerHTML = `<div class="${cls}"><span class="status-dot"></span>${label} &mdash; ${data.mensagem}</div>`;

    document.getElementById('validar-json').textContent = JSON.stringify(data, null, 2);
    showResult('result-validar');
  } catch (err) {
    showAlert('alert-validar', 'Erro ao conectar com a API: ' + err.message);
  } finally {
    setLoading('btn-validar', false);
  }
}

// ---------- INIT ----------
const today = new Date().toISOString().split('T')[0];
document.getElementById('bc-vencimento').value = today;
document.getElementById('b-vencimento').value  = today;
