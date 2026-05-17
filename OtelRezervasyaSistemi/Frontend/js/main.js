const API = 'http://localhost:5000/api';

const api = {
  get: async (path) => {
    const res = await fetch(`${API}${path}`);
    if (!res.ok) throw new Error(await res.text());
    return res.json();
  },
  post: async (path, data) => {
    const res = await fetch(`${API}${path}`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(data)
    });
    if (!res.ok) throw new Error(await res.text());
    return res.json();
  },
  patch: async (path) => {
    const res = await fetch(`${API}${path}`, { method: 'PATCH' });
    if (!res.ok) throw new Error(await res.text());
    return res.text();
  }
};

function showAlert(msg, type = 'success', container = document.body) {
  const el = document.createElement('div');
  el.className = `alert alert-${type}`;
  el.textContent = msg;
  container.prepend(el);
  setTimeout(() => el.remove(), 3500);
}

function stars(n) { return '★'.repeat(n) + '☆'.repeat(5 - n); }

function openModal(id) {
  document.getElementById(id)?.classList.add('active');
}
function closeModal(id) {
  document.getElementById(id)?.classList.remove('active');
}

// Close modal on overlay click
document.addEventListener('click', e => {
  if (e.target.classList.contains('modal-overlay')) {
    e.target.classList.remove('active');
  }
});
