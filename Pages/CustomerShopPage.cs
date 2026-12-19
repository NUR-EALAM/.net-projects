namespace Tier_X_App.Pages;

public static class CustomerShopPage
{
    public const string Html = """
    <!DOCTYPE html>
    <html lang="en">
    <head>
      <meta charset="utf-8">
      <meta name="viewport" content="width=device-width, initial-scale=1">
      <title>Customer Shop</title>
      <style>
        * { box-sizing: border-box; }
        body { margin: 0; font-family: system-ui, sans-serif; background: #0f172a; color: #f8fafc; }
        main { max-width: 1100px; margin: auto; padding: 24px; }
        header, section { background: #1e293b; padding: 20px; border-radius: 12px; margin-bottom: 18px; }
        h1, h2 { margin-top: 0; }
        .grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 12px; }
        article { border: 1px solid #475569; padding: 14px; border-radius: 8px; }
        button, input { padding: 8px 12px; border-radius: 6px; font: inherit; }
        button { background: #2563eb; color: white; border: 0; cursor: pointer; }
        button:disabled { opacity: .5; cursor: not-allowed; }
        input { width: 75px; background: #0f172a; color: white; border: 1px solid #64748b; }
        a { color: #93c5fd; }
        table { width: 100%; border-collapse: collapse; }
        th, td { text-align: left; padding: 10px; border-bottom: 1px solid #475569; }
        .scroll { overflow-x: auto; }
        #message { color: #cbd5e1; }
      </style>
    </head>
    <body>
    <main>
      <header>
        <h1>Customer Shop</h1>
        <p>Browse products and manage your shopping cart.</p>
        <a href="/store">Store dashboard</a>
      </header>
      <section>
        <h2>Products</h2>
        <button id="refresh">Refresh products</button>
        <p id="message" role="status"></p>
        <div id="products" class="grid"></div>
      </section>
      <section>
        <h2>My Cart</h2>
        <p><label>Customer ID <input id="customerId" style="width: min(340px, 70%)" placeholder="Customer GUID"></label> <button id="loadCart">Load cart</button></p>
        <div class="scroll"><table>
          <thead><tr><th>Product</th><th>Quantity</th><th>Subtotal</th><th>Actions</th></tr></thead>
          <tbody id="cart"></tbody>
        </table></div>
        <p id="total"></p>
      </section>
    </main>
    <script>
      let products = [];
      let cart = [];
      let customerId = '';
      const money = n => '$' + Number(n).toFixed(2);
      const message = text => document.getElementById('message').textContent = text;
      function button(text, action) {
        const b = document.createElement('button'); b.textContent = text; b.onclick = action; return b;
      }
      async function request(url, method = 'GET', body) {
        const response = await fetch(url, {
          method, headers: { 'Content-Type': 'application/json' },
          body: body === undefined ? undefined : JSON.stringify(body)
        });
        if (!response.ok) {
          const error = await response.json().catch(() => ({}));
          throw new Error(error.message || 'HTTP ' + response.status);
        }
        return response.status === 204 ? null : response.json();
      }
      const cartUrl = () => '/api/customers/' + encodeURIComponent(customerId) + '/cart';
      async function changeCart(method, productId, quantity) {
        if (!customerId) { message('Enter a customer ID and select Load cart first.'); return; }
        try {
          const result = await request(cartUrl() + '/' + productId, method,
            method === 'DELETE' ? undefined : { quantity });
          cart = result || await request(cartUrl());
          renderCart(); message('Cart updated.');
        } catch (e) { message('Cart: ' + e.message); }
      }
      function renderProducts() {
        const box = document.getElementById('products'); box.replaceChildren();
        for (const p of products) {
          const card = document.createElement('article');
          const title = document.createElement('h3'); title.textContent = p.name;
          const desc = document.createElement('p'); desc.textContent = p.description || '';
          const price = document.createElement('p'); price.textContent = money(p.price) + ' · Stock: ' + p.stock;
          const add = button('Add to cart', () => changeCart('POST', p.id, 1)); add.disabled = p.stock < 1;
          card.append(title, desc, price, add); box.append(card);
        }
      }
      function renderCart() {
        const body = document.getElementById('cart'); body.replaceChildren();
        let total = 0;
        for (const item of cart) {
          const row = body.insertRow(); row.insertCell().textContent = item.productName;
          const input = document.createElement('input'); input.type = 'number'; input.min = 1; input.value = item.quantity;
          row.insertCell().append(input); row.insertCell().textContent = money(item.subtotal); total += Number(item.subtotal);
          row.insertCell().append(button('Update', () => changeCart('PUT', item.productId, Number(input.value))),
            document.createTextNode(' '), button('Remove', () => changeCart('DELETE', item.productId)));
        }
        if (!cart.length) { const c = body.insertRow().insertCell(); c.colSpan = 4; c.textContent = 'Cart is empty.'; }
        document.getElementById('total').textContent = 'Total: ' + money(total);
      }
      async function loadCart() {
        customerId = '';
        const id = document.getElementById('customerId').value.trim();
        try {
          if (!/^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i.test(id))
            throw new Error('Enter a valid customer ID.');
          cart = await request('/api/customers/' + id + '/cart'); customerId = id;
          renderCart(); message('Customer cart loaded.');
        } catch (e) { cart = []; renderCart(); message(e.message); }
      }
      async function loadProducts() {
        try {
          products = await request('/api/Products'); renderProducts();
          message(products.length ? '' : 'No products available yet.');
        } catch (e) { message('Could not load products: ' + e.message); }
      }
      document.getElementById('refresh').onclick = loadProducts;
      document.getElementById('loadCart').onclick = loadCart;
      loadProducts(); renderCart();
    </script>
    </body>
    </html>
    """;
}

