// Dibujos de los productos, en una cuadrícula de 48 × 48. Un producto sin dibujo propio usa la caja.
const shapes = {
  teclado: '<rect x="5" y="15" width="38" height="19" rx="3"/><path d="M11 21h2m5 0h2m5 0h2m5 0h2M11 25h2m5 0h2m5 0h2m5 0h2M15 29.500h18"/>',
  audífono: '<path d="M9 30v-5a15 15 0 0 1 30 0v5"/><rect x="7" y="27" width="7" height="12" rx="3"/><rect x="34" y="27" width="7" height="12" rx="3"/>',
  mouse: '<rect x="14" y="7" width="20" height="34" rx="10"/><path d="M14 20h20M24 7v13"/><path d="M24 12.500v3"/>',
  cargador: '<rect x="12" y="17" width="24" height="23" rx="4"/><path d="M19 17V9m10 8V9M24 22l-4 7h8l-4 7"/>',
  cable: '<path d="M14 6v8M20 6v8"/><rect x="11" y="14" width="12" height="9" rx="2"/><path d="M17 23v8a7 7 0 0 0 14 0v-5"/><rect x="26" y="13" width="10" height="13" rx="2"/><path d="M31 13V7"/>',
  adaptador: '<rect x="6" y="18" width="16" height="12" rx="2"/><rect x="31" y="16" width="11" height="16" rx="2"/><path d="M22 24h9M10 22v4m4-4v4m4-4v4"/>',
  soporte: '<path d="M8 12l30 8M8 12l4 26h24M38 20L20 38"/>',
  monitor: '<rect x="5" y="8" width="38" height="25" rx="3"/><path d="M24 33v7m-9 0h18"/>',
  silla: '<rect x="15" y="5" width="18" height="18" rx="4"/><rect x="12" y="26" width="24" height="5" rx="2"/><path d="M24 23v3m0 5v6M14 42l10-5 10 5"/>',
  funda: '<rect x="6" y="11" width="36" height="26" rx="5"/><path d="M6 19h36M33 19v4"/>',
  mochila: '<path d="M12 41V20a12 12 0 0 1 24 0v21z"/><path d="M19 9V7a5 5 0 0 1 10 0v2M17 41V30h14v11M19 20h10"/>',
  parlante: '<rect x="12" y="5" width="24" height="38" rx="4"/><circle cx="24" cy="29" r="7.500"/><circle cx="24" cy="13.500" r="3"/>',
  cámara: '<circle cx="24" cy="19" r="13"/><circle cx="24" cy="19" r="5"/><path d="M24 32v5m-9 4a9 4 0 0 1 18 0z"/>',
  lámpara: '<path d="M14 41h18M23 41l-9-17 13-12"/><path d="M22 8l14 12c-5 4-13 2-14-12z"/>',
  libreta: '<rect x="11" y="6" width="27" height="36" rx="3"/><path d="M8 13h6M8 21h6M8 29h6M8 36h6M20 16h12M20 23h12"/>',
  agenda: '<rect x="8" y="9" width="32" height="32" rx="3"/><path d="M8 18h32M16 5v8m16-8v8M15 25h4m5 0h4m-13 8h4m5 0h4"/>',
  lapicero: '<path d="M34 7l7 7-25 25-10 3 3-10zM29 12l7 7"/>',
  marcador: '<path d="M17 20h14v21H17zM19 20v-6l10-7v13M17 34h14"/>',
  taza: '<path d="M9 14h24v18a8 8 0 0 1-8 8h-8a8 8 0 0 1-8-8z"/><path d="M33 18h3a5 5 0 0 1 0 12h-3"/>',
  estuche: '<rect x="5" y="16" width="38" height="18" rx="8"/><path d="M11 22h24m0 0v5"/>',
  caja: '<path d="M7 15l17-8 17 8v19l-17 8-17-8zM7 15l17 8 17-8M24 23v19"/>'
};

export function picture(name, tone) {
  const box = document.createElement('div');
  box.className = `pic tone-${tone}`;
  box.setAttribute('aria-hidden', 'true');
  box.innerHTML = `<svg viewBox="0 0 48 48">${shapes[name.toLowerCase().split(' ')[0]] ?? shapes.caja}</svg>`;
  return box;
}
