using System.Net;
using Tier_X_App.BLL;
using Tier_X_App.BLL.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddBusinessLogic(connectionString);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.None
        : CookieSecurePolicy.Always;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.UseSession();

app.MapControllers();

// C# + HTML Frontend served at both "/" and "/store"
async Task<IResult> RenderStorePage(HttpContext ctx, IStoreService storeService, ILoggerFactory loggerFactory)
{
    var email = ctx.Session.GetString("UserEmail");
    var role = ctx.Session.GetString("UserRole");

    string rows;
    try
    {
        var products = await storeService.GetProducts();
        rows = products.Any()
            ? string.Join("", products.Select(p =>
                $"<tr><td><strong>{WebUtility.HtmlEncode(p.name)}</strong></td>" +
                $"<td>{WebUtility.HtmlEncode(p.description ?? "-")}</td>" +
                $"<td>${p.price:0.00}</td>" +
                $"<td>{p.stock}</td>" +
                $"<td>{WebUtility.HtmlEncode(p.sellerEmail ?? "-")}</td>" +
                $"<td><input id=\"qty-{p.id}\" type=\"number\" min=\"1\" max=\"{p.stock}\" value=\"1\" style=\"width:65px\" /> " +
                $"<button onclick=\"placeOrder('{p.id}')\" {(p.stock < 1 ? "disabled" : "")}>Buy</button></td></tr>"))
            : "<tr><td colspan=\"6\">No products available yet.</td></tr>";
    }
    catch (Exception ex)
    {
        loggerFactory.CreateLogger("StorePage").LogError(ex, "Failed to load products for the store page.");
        rows = "<tr><td colspan=\"6\" style=\"color:#f87171;\">The store is temporarily unavailable. Please try again later.</td></tr>";
    }

    var sessionText = string.IsNullOrEmpty(email)
        ? "Not logged in"
        : $"Logged in as {WebUtility.HtmlEncode(email)} ({WebUtility.HtmlEncode(role)})";

    var html = $$"""
    <!DOCTYPE html>
    <html lang="en">
    <head>
      <meta charset="UTF-8" />
      <meta name="viewport" content="width=device-width, initial-scale=1.0" />
      <title>Tier_X_App Store</title>
      <style>
        :root { color-scheme: dark; }
        * { box-sizing: border-box; }
        header { padding: 18px 0 22px; }
        header h1 { margin: 0 0 8px; }
        nav { display: flex; flex-wrap: wrap; gap: 14px; margin-top: 16px; }
        nav a { color: #93c5fd; text-decoration: none; }
        .scroll-table { overflow-x: auto; }
        .muted { color: #cbd5e1; font-size: .9rem; }
        .card h3 { margin-top: 0; }
        .card { box-shadow: 0 6px 18px #0002; }
        @media (max-width: 600px) { body { margin: 12px; } input, select { max-width: 100%; } }
        body { font-family: system-ui, sans-serif; background: #0f172a; color: #f8fafc; margin: 24px; }
        .container { max-width: 1000px; margin: 0 auto; }
        .card { background: #1e293b; border: 1px solid #334155; border-radius: 8px; padding: 16px; margin-bottom: 18px; }
        input, select { padding: 8px; margin: 4px 6px 10px 0; border-radius: 6px; border: 1px solid #475569; background: #0f172a; color: #fff; }
        button { padding: 8px 14px; border: none; border-radius: 6px; background: #3b82f6; color: #fff; cursor: pointer; font-weight: 600; }
        button:hover { background: #2563eb; }
        table { width: 100%; border-collapse: collapse; margin-top: 10px; }
        th, td { text-align: left; padding: 8px; border-bottom: 1px solid #334155; }
        #status { padding: 10px; background: #1e293b; border-left: 4px solid #22c55e; margin-bottom: 16px; }
      </style>
    </head>
    <body>
      <div class="container">
        <header>
          <h1>Tier_X_App E-Commerce Store</h1>
          <nav><a href="#products">Products</a><a href="#employees">Employees</a><a href="#customer">Customer</a><a href="#orders">Orders</a></nav>
        </header>
        <p id="sessionInfo">{{sessionText}}</p>
        <div id="status">Ready.</div>

        <div class="card">
          <h3>Register / Login</h3>
          <input id="email" type="email" placeholder="Email" autocomplete="username" />
          <input id="password" type="password" placeholder="Password (minimum 12 characters for new accounts)" autocomplete="current-password" />
          <input id="adminBootstrapKey" type="password" placeholder="First admin setup key (optional)" autocomplete="off" />
          <button onclick="auth('/api/User/register')">Register as Customer</button>
          <button onclick="auth('/api/User/login')">Login</button>
          <button onclick="logout()">Logout</button>
        </div>

        <div class="card">
          <h3>Add Product (Admin Session)</h3>
          <input id="pName" placeholder="Name" value="Mechanical Keyboard" />
          <input id="pDesc" placeholder="Description" value="Tactile switches" />
          <input id="pPrice" type="number" step="0.01" placeholder="Price" value="79.99" />
          <input id="pStock" type="number" placeholder="Stock" value="15" /><br/>
          <button onclick="createProduct()">Create Product</button>
        </div>

        <div class="card" id="products">
          <h3>Products</h3>
          <div class="scroll-table"><table>
            <thead><tr><th>Name</th><th>Description</th><th>Price</th><th>Stock</th><th>Seller</th><th>Order</th></tr></thead>
            <tbody id="productsBody">{{rows}}</tbody>
          </table></div>
        </div>

        <div class="card" id="employees">
          <h3>Employees</h3>
          <p class="muted">Admins can create employee accounts here. Use a unique password with at least 12 characters.</p>
          <input id="employeeEmail" type="email" placeholder="Employee email" autocomplete="off" />
          <input id="employeePassword" type="password" placeholder="Temporary password (12+ characters)" minlength="12" autocomplete="new-password" />
          <button onclick="createEmployee()">Create Employee</button>
          <button onclick="loadEmployees()">Refresh Employees</button>
          <div class="scroll-table"><table>
            <thead><tr><th>Email</th><th>Role</th></tr></thead>
            <tbody id="employeesBody"><tr><td colspan="2">Select Refresh Employees to load records.</td></tr></tbody>
          </table></div>
        </div>

        <div class="card" id="customer">
          <h3>Customer</h3>
          <p class="muted">Customer account details appear in the session summary above. Your current orders are shown below.</p>
        </div>

        <div class="card" id="orders">
          <h3>My Orders</h3>
          <input id="address" value="Dhaka, Bangladesh" />
          <button onclick="loadOrders()">Refresh My Orders</button>
          <table>
            <thead><tr><th>Product</th><th>Qty</th><th>Total</th><th>Address</th></tr></thead>
            <tbody id="ordersBody"><tr><td colspan="4">Log in to view orders.</td></tr></tbody>
          </table>
        </div>
      </div>

      <script>
        const setStatus = (m) => document.getElementById('status').textContent = m;
        async function loadEmployees() {
          const body = document.getElementById('employeesBody');
          try {
            const employees = await req('/api/Employees');
            body.replaceChildren();
            if (!employees.length) {
              const cell = body.insertRow().insertCell();
              cell.colSpan = 2;
              cell.textContent = 'No employees found.';
            }
            for (const employee of employees) {
              const row = body.insertRow();
              row.insertCell().textContent = employee.email;
              row.insertCell().textContent = employee.role;
            }
          } catch (e) { setStatus(`Employees: ${e.message}`); }
        }
        async function createEmployee() {
          const emailInput = document.getElementById('employeeEmail');
          const passwordInput = document.getElementById('employeePassword');
          const email = emailInput.value.trim();
          const password = passwordInput.value;
          if (!email || password.length < 12) {
            setStatus('Enter a valid employee email and a password of at least 12 characters.');
            return;
          }
          try {
            const employee = await req('/api/Employees', 'POST', { email, password });
            passwordInput.value = '';
            setStatus(`Employee created: ${employee.email}`);
            await loadEmployees();
          } catch (e) { setStatus(`Could not create employee: ${e.message}`); }
        }
        async function req(url, method = 'GET', body = null) {
          const r = await fetch(url, {
            method,
            credentials: 'same-origin',
            headers: { 'Content-Type': 'application/json' },
            body: body ? JSON.stringify(body) : undefined
          });
          const txt = await r.text();
          let data = null; try { data = txt ? JSON.parse(txt) : null; } catch { data = txt; }
          if (!r.ok) throw new Error(data?.message || data?.title || `HTTP ${r.status}`);
          return data;
        }
        async function auth(url) {
          try {
            const payload = {
              email: document.getElementById('email').value,
              password: document.getElementById('password').value
            };
            if (url.endsWith('/register')) {
              const bootstrapKey = document.getElementById('adminBootstrapKey').value;
              if (bootstrapKey) payload.adminBootstrapKey = bootstrapKey;
            }
            const u = await req(url, 'POST', payload);
            document.getElementById('sessionInfo').textContent = `Logged in as ${u.email} (${u.role})`;
            setStatus(`Success: ${u.email} (${u.role})`);
            loadOrders();
          } catch (e) { setStatus(`Error: ${e.message}`); }
        }
        async function logout() {
          await req('/api/User/logout', 'POST');
          document.getElementById('sessionInfo').textContent = 'Not logged in';
          setStatus('Logged out.');
        }
        async function createProduct() {
          try {
            await req('/api/Products', 'POST', {
              name: document.getElementById('pName').value,
              description: document.getElementById('pDesc').value,
              price: parseFloat(document.getElementById('pPrice').value),
              stock: parseInt(document.getElementById('pStock').value, 10)
            });
            setStatus('Product created. Reloading...');
            location.reload();
          } catch (e) { setStatus(`Error: ${e.message}`); }
        }
        async function placeOrder(productId) {
          try {
            const quantity = parseInt(document.getElementById(`qty-${productId}`).value, 10) || 1;
            const shippingAddress = document.getElementById('address').value;
            await req('/api/Orders', 'POST', { productId, quantity, shippingAddress });
            setStatus('Order placed!');
            loadOrders();
          } catch (e) { setStatus(`Error: ${e.message}`); }
        }
        async function loadOrders() {
          try {
            const orders = await req('/api/Orders/my');
            const body = document.getElementById('ordersBody');
            body.replaceChildren();
            if (!orders.length) {
              const emptyRow = body.insertRow();
              const cell = emptyRow.insertCell();
              cell.colSpan = 4;
              cell.textContent = 'No orders yet.';
              return;
            }
            for (const order of orders) {
              const row = body.insertRow();
              row.insertCell().textContent = order.productName;
              row.insertCell().textContent = String(order.quantity);
              row.insertCell().textContent = `$${Number(order.totalPrice).toFixed(2)}`;
              row.insertCell().textContent = order.shippingAddress;
            }
          } catch (e) { setStatus(`Orders: ${e.message}`); }
        }
      </script>
    </body>
    </html>
    """;

    return Results.Content(html, "text/html");
}

app.MapGet("/", RenderStorePage);
app.MapGet("/store", RenderStorePage);
app.MapGet("/customer", () => Results.Content(Tier_X_App.Pages.CustomerShopPage.Html, "text/html"));

app.Run();
