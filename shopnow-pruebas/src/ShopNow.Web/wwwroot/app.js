import { picture } from './icons.js';

// ---------- Utilidades ----------

const $ = id => document.getElementById(id);
const main = $('main');

/** Crea un elemento. Los textos siempre se insertan como texto, nunca como HTML. */
function h(tag, props = {}, ...children) {
  const e = document.createElement(tag);
  for (const [k, v] of Object.entries(props)) {
    if (v === undefined || v === null || v === false) continue;
    if (k.startsWith('on')) e.addEventListener(k.slice(2), v);
    else if (k === 'class') e.className = v;
    else if (k in e && typeof v !== 'string') e[k] = v;
    else e.setAttribute(k, v);
  }
  e.append(...children.flat(Infinity).filter(c => c !== null && c !== undefined && c !== false));
  return e;
}

// Los importes llegan como texto con dos decimales; se comparan en céntimos para evitar errores de coma flotante.
const cents = s => Math.round(Number(s) * 100);
const soles = s => 'S/ ' + (typeof s === 'number' ? (s / 100).toFixed(2) : s);
const date = (s, options = { dateStyle: 'medium', timeStyle: 'short' }) => new Intl.DateTimeFormat('es-PE', { ...options, timeZone: 'America/Lima' }).format(new Date(s));
const plural = (n, one, many) => `${n} ${n === 1 ? one : many}`;
const shortId = id => id.slice(0, 8).toUpperCase();

let toastTimer;
function toast(...content) {
  clearTimeout(toastTimer);
  $('toast').replaceChildren(h('div', {}, ...content));
  toastTimer = setTimeout(() => $('toast').replaceChildren(), 5000);
}

// ---------- API ----------

class ApiError extends Error {
  constructor(status, body) { super(body.message ?? 'Ocurrió un error. Inténtalo de nuevo.'); this.status = status; Object.assign(this, body); }
}
class NetworkError extends Error {
  constructor() { super('No hay conexión con la tienda. Comprueba que siga abierta e inténtalo de nuevo.'); }
}

let options, customer, token;

async function send(method, path, { body, key } = {}) {
  let r;
  try {
    r = await fetch(path, {
      method,
      headers: { ...(token && { Authorization: `Bearer ${token}` }), ...(body && { 'Content-Type': 'application/json' }), ...(key && { 'Idempotency-Key': key }) },
      body: body && (typeof body === 'string' ? body : JSON.stringify(body))
    });
    const data = await r.json();
    if (r.ok) return data;
    throw new ApiError(r.status, data);
  } catch (e) {
    throw e instanceof ApiError ? e : new NetworkError();
  }
}

async function login() {
  const who = customer;
  token = undefined;
  const session = await send('POST', '/demo/session', { body: { customer: who } });
  if (who === customer) token = session.token;
}

/** Renueva la credencial una vez si venció o si la tienda se reinició. */
async function api(method, path, request) {
  if (!token) await login();
  try { return await send(method, path, request); }
  catch (e) {
    if (e.status !== 401) throw e;
    await login();
    return send(method, path, request);
  }
}

// ---------- Componentes ----------

const tone = category => options.categories.indexOf(category) === -1 ? 0 : [1, 0, 2, 3][options.categories.indexOf(category)] ?? 0;
const photo = p => picture(p.name, tone(p.category));
const sumsList = a => h('dl', { class: 'sums' },
  [['Subtotal', a.subtotal], ['Descuento', cents(a.discount) ? '−' : '', a.discount], ['IGV', a.igv], ['Envío', a.shipping]].map(r => {
    const [label, sign, value] = r.length === 3 ? r : [r[0], '', r[1]];
    return [h('dt', {}, label), h('dd', { class: 'num' }, sign + soles(value))];
  }),
  h('dt', { class: 'total' }, 'Total'), h('dd', { class: 'total num' }, soles(a.total)));
const notice = (kind, ...content) => h('div', { class: `notice ${kind}`, role: 'alert' }, ...content);
const statusTag = s => h('span', { class: `status ${s}` }, s[0] + s.slice(1).toLowerCase());
const empty = (title, text, link, label) => h('div', { class: 'empty' }, h('h1', {}, title), h('p', {}, text), h('a', { class: 'button', href: link }, label));
const pager = (data, href) => data.totalPages > 1 && h('nav', { class: 'pager', 'aria-label': 'Páginas' },
  data.page > 1 && h('a', { href: href(data.page - 1) }, 'Anterior'),
  h('span', {}, `Página ${data.page} de ${data.totalPages}`),
  data.page < data.totalPages && h('a', { href: href(data.page + 1) }, 'Siguiente'));
const stockText = n => n === 0 ? h('p', { class: 'none small' }, 'Agotado')
  : n <= 5 ? h('p', { class: 'low small' }, n === 1 ? 'Queda 1 unidad' : `Quedan ${n} unidades`) : h('p', { class: 'muted small' }, 'Disponible');

function showCount(cart) {
  const n = cart.items.reduce((s, i) => s + i.quantity, 0);
  $('count').textContent = n;
  $('count').hidden = n === 0;
}

// Si se corta la conexión, el siguiente intento repite la misma clave: así el producto no se suma dos veces.
const addKeys = new Map();
async function addToCart(button, product, quantity) {
  const id = `${customer}|${product.id}|${quantity}`;
  if (!addKeys.has(id)) addKeys.set(id, crypto.randomUUID());
  button.disabled = true;
  try {
    showCount(await api('POST', '/v1/cart/items', { body: { productId: product.id, quantity }, key: addKeys.get(id) }));
    addKeys.delete(id);
    toast(`${product.name} está en tu carrito.`, h('a', { href: '#/carrito' }, 'Ver carrito'));
  } catch (e) {
    if (!(e instanceof NetworkError)) addKeys.delete(id);
    toast(e.code === 'INSUFFICIENT_STOCK' ? 'No hay más unidades disponibles de este producto.' : e.message);
  } finally { button.disabled = false; }
}

// ---------- Pantallas ----------

async function catalog(_, query) {
  const page = Number(query.get('p')) || 1, category = query.get('c');
  const href = (p, c = category) => '#/?' + new URLSearchParams({ ...(c && { c }), ...(p > 1 && { p }) });
  const data = await send('GET', '/v1/products?' + new URLSearchParams({ page, ...(category && { category }) }));
  // El listado no incluye el descuento; está en el detalle de cada producto.
  const details = await Promise.all(data.items.map(p => send('GET', `/v1/products/${p.id}`)));
  return ['Catálogo',
    h('h1', {}, 'Catálogo'),
    h('div', { class: 'chips' }, [null, ...options.categories].map(c =>
      h('a', { href: href(1, c), 'aria-current': c === category && 'true' }, c ?? 'Todo'))),
    data.items.length === 0 ? h('p', {}, 'No hay productos en esta página.') : h('ul', { class: 'grid' }, details.map(p =>
      h('li', { class: 'card' + (p.stock ? '' : ' out') },
        photo(p),
        p.currentDiscount && h('span', { class: 'off' }, `−${p.currentDiscount.percentage}%`),
        h('h2', {}, h('a', { href: `#/producto/${p.id}` }, p.name)),
        h('p', { class: 'muted small' }, p.description),
        h('p', { class: 'price num' }, soles(p.price), ' ', h('small', {}, 'sin IGV')),
        stockText(p.stock),
        h('button', { class: 'plain', disabled: !p.stock, 'aria-label': `Agregar ${p.name}`, onclick: e => addToCart(e.currentTarget, p, 1) }, 'Agregar')))),
    pager(data, href)];
}

async function product(id) {
  const p = await send('GET', `/v1/products/${encodeURIComponent(id)}`);
  const quantity = h('select', {}, Array.from({ length: Math.min(5, p.stock) }, (_, i) => h('option', {}, String(i + 1))));
  return [p.name,
    h('p', {}, h('a', { href: '#/' }, 'Volver al catálogo')),
    h('div', { class: 'detail' }, photo(p), h('div', {},
      h('h1', {}, p.name),
      h('p', {}, p.description),
      h('p', { class: 'price num' }, soles(p.price), ' ', h('small', {}, 'sin IGV')),
      p.currentDiscount && h('p', {}, h('span', { class: 'off' }, `−${p.currentDiscount.percentage}%`), ' Se aplica en el carrito. El descuento máximo por pedido es del 30%.'),
      stockText(p.stock),
      p.stock > 0 && h('div', { class: 'buy' }, h('label', {}, 'Cantidad', quantity),
        h('button', { onclick: e => addToCart(e.currentTarget, p, Number(quantity.value)) }, 'Agregar al carrito')),
      h('p', { class: 'muted small' }, h('br'), 'Puedes comprar hasta 5 unidades por pedido. El stock se reserva al generar el pedido.')))];
}

// Lo escrito en el formulario se conserva si cambian los precios o se edita el carrito.
let address = {};
const fieldNames = { addressLine: 'Escribe la dirección.', district: 'Elige un distrito.', phone: 'Escribe un celular de 9 dígitos que empiece con 9.' };

async function cart(_, __, message) {
  const [data, sums] = await Promise.all([api('GET', '/v1/cart'), api('GET', '/v1/cart/summary')]);
  showCount(data);
  if (data.items.length === 0)
    return ['Carrito', message, empty('Tu carrito está vacío', 'Agrega productos del catálogo para generar un pedido.', '#/', 'Ver el catálogo')];
  const details = await Promise.all(data.items.map(i => send('GET', `/v1/products/${i.productId}`)));

  const change = async (control, method, id, body) => {
    control.disabled = true;
    let problem;
    try { await api(method, `/v1/cart/items/${id}`, { body }); }
    catch (e) { problem = notice('bad', h('p', {}, e.message)); }
    show(problem);
  };

  const rows = data.items.map((i, n) => {
    const p = details[n], most = Math.min(5, p.stock), short = i.quantity > p.stock;
    const choices = Array.from({ length: most }, (_, k) => k + 1);
    if (!choices.includes(i.quantity)) choices.push(i.quantity);
    return h('li', { class: 'row' }, photo(p),
      h('div', {}, h('strong', {}, h('a', { href: `#/producto/${i.productId}` }, i.name)), h('span', { class: 'muted small num' }, `${soles(i.unitPrice)} c/u`),
        p.currentDiscount && h('span', { class: 'low small' }, ` −${p.currentDiscount.percentage}%`),
        short && h('div', { class: 'error' }, p.stock ? `Solo quedan ${p.stock}. Reduce la cantidad.` : 'Agotado. Quítalo para continuar.'),
        h('div', {}, h('button', { class: 'link', 'aria-label': `Quitar ${i.name}`, onclick: e => change(e.currentTarget, 'DELETE', i.productId) }, 'Quitar'))),
      h('select', { 'aria-label': `Cantidad de ${i.name}`, onchange: e => change(e.currentTarget, 'PATCH', i.productId, { quantity: Number(e.currentTarget.value) }) },
        choices.map(q => h('option', { value: String(q), selected: q === i.quantity }, String(q)))),
      h('span', { class: 'sum num' }, soles(i.subtotal)));
  });

  const field = (name, label, control, full) => {
    const error = h('span', { class: 'error', id: `${name}-error` });
    control.name = name;
    control.value = address[name] ?? '';
    control.setAttribute('aria-describedby', error.id);
    control.addEventListener('input', () => { address[name] = control.value; control.removeAttribute('aria-invalid'); error.textContent = ''; });
    return h('label', { class: 'field' + (full ? ' full' : '') }, label, control, error);
  };
  const form = h('form', { class: 'form', id: 'address', novalidate: '', onsubmit: e => { e.preventDefault(); order(e.currentTarget, data, sums); } },
    field('addressLine', 'Dirección', h('input', { maxlength: '150', autocomplete: 'street-address' }), true),
    field('district', 'Distrito (Lima o Callao)', h('select', {}, h('option', { value: '' }, 'Elige un distrito'), options.districts.map(d => h('option', {}, d)))),
    field('phone', 'Celular', h('input', { inputmode: 'numeric', maxlength: '9', autocomplete: 'tel-national' })));

  const missing = cents(options.minimumSubtotal) - cents(sums.subtotal);
  const toFree = cents(options.freeShippingFrom) - (cents(sums.subtotal) - cents(sums.discount));
  const blocked = missing > 0 || data.items.some((i, n) => i.quantity > details[n].stock);
  return ['Carrito',
    h('h1', {}, 'Carrito'), message,
    h('div', { class: 'split' },
      h('div', {}, h('ul', { class: 'rows' }, rows), h('h2', {}, 'Dirección de envío'), form),
      h('section', { class: 'box side', 'aria-label': 'Resumen' }, h('h2', {}, 'Resumen'), sumsList(sums),
        h('p', { class: 'small muted' }, h('br'), toFree > 0 ? `Agrega ${soles(toFree)} más, después de descuentos y sin IGV, para tener envío gratuito.` : 'Tu envío es gratuito.'),
        missing > 0 && h('p', { class: 'error' }, `La compra mínima es ${soles(cents(options.minimumSubtotal))}. Te faltan ${soles(missing)}.`),
        h('button', { type: 'submit', form: 'address', disabled: blocked, id: 'submit' }, 'Generar pedido'),
        h('p', { class: 'small muted' }, h('br'), 'Tendrás 30 minutos para pagarlo.')))];
}

async function order(form, data, sums) {
  let first;
  for (const [name, text] of Object.entries(fieldNames)) {
    const control = form.elements[name], value = control.value.trim();
    if (name === 'phone' ? /^9\d{8}$/.test(value) : value) continue;
    control.setAttribute('aria-invalid', 'true');
    $(`${name}-error`).textContent = text;
    first ??= control;
  }
  if (first) return first.focus();

  const value = name => form.elements[name].value.trim();
  const body = JSON.stringify({
    expectedPrices: data.items.map(i => ({ productId: i.productId, unitPrice: i.unitPrice })),
    expectedTotal: sums.total,
    shippingAddress: { addressLine: value('addressLine'), district: value('district'), phone: value('phone') }
  });
  // La clave se conserva aunque se recargue la página: si no llegó la respuesta, el reintento recupera el mismo pedido.
  const slot = `pedido-${customer}`;
  let attempt = JSON.parse(sessionStorage.getItem(slot));
  if (attempt?.body !== body) attempt = { key: crypto.randomUUID(), body };
  sessionStorage.setItem(slot, JSON.stringify(attempt));

  $('submit').disabled = true;
  $('submit').textContent = 'Generando…';
  try {
    const created = await api('POST', '/v1/orders', { body, key: attempt.key });
    sessionStorage.removeItem(slot);
    address = {};
    showCount({ items: [] });
    location.hash = `#/pedido/${created.id}`;
  } catch (e) {
    if (!(e instanceof NetworkError)) sessionStorage.removeItem(slot);
    if (e instanceof NetworkError) {
      $('submit').disabled = false;
      $('submit').textContent = 'Reintentar';
      return toast('No hubo respuesta de la tienda. Reinténtalo: no se creará un pedido duplicado.');
    }
    await show(explain(e, data, sums));
  }
}

function explain(e, data, sums) {
  if (e.code === 'PRICE_CHANGED') {
    const before = Object.fromEntries(data.items.map(i => [i.productId, i.unitPrice]));
    const changed = e.items.filter(i => i.unitPrice !== before[i.productId]);
    return notice('', h('p', {}, h('strong', {}, `El total cambió de ${soles(sums.total)} a ${soles(e.amounts.total)}.`), ' Todavía no se generó el pedido.'),
      changed.length > 0 && h('ul', {}, changed.map(i => h('li', {}, `${i.name}: de ${soles(before[i.productId])} a ${soles(i.unitPrice)}`))),
      h('p', {}, 'Si estás de acuerdo, vuelve a pulsar «Generar pedido».'));
  }
  if (e.code === 'PENDING_ORDER_EXISTS')
    return notice('', h('p', {}, 'Ya tienes un pedido pendiente. Págalo o espera a que venza para generar otro. ', h('a', { href: `#/pedido/${e.orderId}` }, 'Ver el pedido')));
  if (e.field === 'expectedPrices') return notice('', h('p', {}, 'Tu carrito cambió en otra ventana. Revísalo antes de generar el pedido.'));
  return notice('bad', h('p', {}, fieldNames[e.field] ?? e.message));
}

async function orderDetail(id, _, message) {
  const turn = current;
  const path = encodeURIComponent(id);
  const [o, payment] = await Promise.all([api('GET', `/v1/orders/${path}`), api('GET', `/demo/orders/${path}/payment`)]);
  const pay = async (button, action) => {
    button.disabled = true;
    let result;
    try {
      const p = await api('POST', `/demo/orders/${path}/payment`, { body: { action } });
      if (action === 'reject' && p.status === 'PENDIENTE') result = notice('bad', h('p', {}, `El pago fue rechazado. Puedes intentarlo de nuevo. Plazo: ${date(p.deadline, { timeStyle: 'short' })}`));
    } catch (e) { result = notice('bad', h('p', {}, e.message)); }
    show(result);
  };

  let panel;
  if (o.status === 'PENDIENTE') {
    const clock = h('p', { class: 'clock', role: 'timer' });
    const tick = () => {
      if (turn !== current) return clearInterval(ticker);
      const left = Math.max(0, Math.ceil((new Date(payment.deadline) - Date.now()) / 1000));
      clock.textContent = `${Math.floor(left / 60)}:${String(left % 60).padStart(2, '0')}`;
      if (left === 0) { clearInterval(ticker); setTimeout(show, 1500); }
    };
    const ticker = setInterval(tick, 1000);
    tick();
    panel = payment.started
      ? [h('h2', {}, 'Pago simulado'), h('p', {}, 'Elige la respuesta del banco. No se cobra nada.'), clock, h('p', { class: 'small muted' }, 'Si no hay respuesta en este plazo, el pedido se cancela.'),
        h('button', { onclick: e => pay(e.currentTarget, 'approve') }, 'Aprobar el pago'), h('button', { class: 'plain', onclick: e => pay(e.currentTarget, 'reject') }, 'Rechazar el pago')]
      : [h('h2', {}, 'Paga tu pedido'), h('p', {}, 'Tus productos están reservados durante:'), clock,
        h('button', { onclick: e => pay(e.currentTarget, 'start') }, `Pagar ${soles(o.amounts.total)}`)];
  } else if (o.status === 'CONFIRMADO') panel = [h('h2', {}, 'Pedido confirmado'), h('p', {}, 'Recibimos tu pago. No tienes que hacer nada más.')];
  else panel = [h('h2', {}, 'Pedido cancelado'), h('p', {}, 'No se completó el pago a tiempo y los productos volvieron al stock. Para comprarlos, agrégalos otra vez al carrito.'), h('a', { class: 'button', href: '#/' }, 'Ver el catálogo')];

  return [`Pedido ${shortId(o.id)}`,
    h('p', {}, h('a', { href: '#/pedidos' }, 'Volver a mis pedidos')),
    h('h1', {}, `Pedido ${shortId(o.id)} `, statusTag(o.status)), message,
    h('div', { class: 'split' },
      h('div', {},
        h('ul', { class: 'rows' }, o.items.map(i => h('li', { class: 'row' }, picture(i.name, 0),
          h('div', {}, h('strong', {}, i.name), h('span', { class: 'muted small num' }, `${soles(i.unitPrice)} c/u`)), h('span', { class: 'num' }, `× ${i.quantity}`), h('span', { class: 'sum num' }, soles(i.subtotal))))),
        sumsList(o.amounts), h('br'),
        h('h2', {}, 'Envío'), h('p', {}, o.customer.name, h('br'), o.shippingAddress.addressLine, h('br'), o.shippingAddress.district, h('br'), `Celular ${o.shippingAddress.phone}`),
        h('p', { class: 'muted small id' }, `Creado el ${date(o.createdAt)}`, h('br'), `Identificador: ${o.id}`)),
      h('section', { class: 'box side', 'aria-label': 'Estado del pago' }, panel))];
}

async function orders(_, query) {
  const page = Number(query.get('p')) || 1;
  const data = await api('GET', `/v1/orders?page=${page}`);
  if (data.totalItems === 0) return ['Mis pedidos', empty('Todavía no tienes pedidos', 'Cuando generes uno, podrás ver aquí su estado.', '#/', 'Ver el catálogo')];
  return ['Mis pedidos', h('h1', {}, 'Mis pedidos'),
    h('p', { class: 'muted' }, plural(data.totalItems, 'pedido', 'pedidos') + ', del más reciente al más antiguo'),
    h('ul', { class: 'orders' }, data.items.map(o => h('li', {},
      h('div', {}, h('a', { href: `#/pedido/${o.id}` }, shortId(o.id)), h('div', { class: 'muted small' }, date(o.createdAt))),
      h('span', { class: 'items' }, o.items.map(i => `${i.quantity} × ${i.name}`).join(', ')),
      h('span', {}, statusTag(o.status)), h('span', { class: 'sum num' }, soles(o.amounts.total))))),
    pager(data, p => `#/pedidos?p=${p}`)];
}

// ---------- Navegación ----------

const routes = { '': [catalog, 'catalogo'], producto: [product, 'catalogo'], carrito: [cart, 'carrito'], pedidos: [orders, 'pedidos'], pedido: [orderDetail, 'pedidos'] };
let current = 0, lastHash;

/** Muestra la pantalla de la dirección actual. Si el usuario ya pasó a otra, descarta el resultado. */
async function show(message) {
  const turn = ++current, moved = location.hash !== lastHash;
  if (moved) $('toast').replaceChildren();
  lastHash = location.hash;
  const [path, query] = location.hash.replace(/^#\/?/, '').split('?');
  const [name, id] = path.split('/');
  const [view, section] = routes[name] ?? [];
  for (const a of document.querySelectorAll('[data-nav]')) a.dataset.nav === section ? a.setAttribute('aria-current', 'page') : a.removeAttribute('aria-current');
  let title, content;
  try {
    if (!view) throw new ApiError(404, {});
    [title, ...content] = await view(id, new URLSearchParams(query), message instanceof Node ? message : undefined);
  } catch (e) {
    if (!(e instanceof ApiError || e instanceof NetworkError)) console.error(e);
    title = 'Error';
    content = e.status === 404 || e.status === 400
      ? [empty('No encontramos esta página', 'El producto o el pedido no existe, o pertenece a otro cliente.', '#/', 'Ver el catálogo')]
      : [h('div', { class: 'empty' }, h('h1', {}, 'No se pudo cargar la página'), h('p', {}, e.message), h('button', { onclick: show }, 'Reintentar'))];
  }
  if (turn !== current) return;
  document.title = `${title} | ShopNow`;
  main.replaceChildren(...content.filter(Boolean));
  if (moved) scrollTo(0, 0);
  if (moved && turn > 1) main.focus({ preventScroll: true });
  if (message instanceof Node) message.scrollIntoView({ block: 'nearest' });
}

async function start() {
  try { options = await send('GET', '/demo/options'); }
  catch (e) { return main.replaceChildren(h('div', { class: 'empty' }, h('h1', {}, 'No se pudo abrir la tienda'), h('p', {}, e.message), h('button', { onclick: start }, 'Reintentar'))); }
  options.districts.sort((a, b) => a.localeCompare(b, 'es'));
  const saved = localStorage.getItem('cliente');
  customer = options.customers.some(c => c.id === saved) ? saved : options.customers[0].id;
  $('customer').replaceChildren(...options.customers.map(c => h('option', { value: c.id, selected: c.id === customer }, c.name)));
  const refresh = () => api('GET', '/v1/cart').then(showCount, () => { });
  $('customer').addEventListener('change', e => {
    customer = e.target.value;
    localStorage.setItem('cliente', customer);
    token = undefined;
    address = {};
    refresh();
    if (location.hash.startsWith('#/pedido/')) location.hash = '#/pedidos'; else show();
  });
  addEventListener('hashchange', show);
  refresh();
  await show();
}

start();
