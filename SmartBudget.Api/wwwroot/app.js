const CURRENCY_NAMES = { 1: "USD", 2: "EUR", 3: "PLN", 4: "BYN" };

// UI text translations for EN, PL, RU
const I18N = {
  en: {
    login: "Login", register: "Register", logout: "Logout", email: "Email",
    password: "Password", income: "Income", expense: "Expense", balance: "Balance",
    expenseBreakdown: "Expense Breakdown", noData: "No transactions for this period",
    addTransaction: "New Transaction", save: "Save", newCategory: "New Category",
    transactions: "Transactions", notePlaceholder: "Description (optional)",
    catPlaceholder: "Category name", ratesDate: "Rates", verifyCodeLabel: "6-digit code", 
    verifyBtn: "Confirm", back: "Back", verifyHintPrefix: "Code sent to",
    AUTH_EMAIL_NOT_CONFIRMED: "Email is not confirmed",
    AUTH_INVALID_VERIFICATION_CODE: "Invalid or expired verification code", codeSentTo: "Code sent to (check Spam folder if not found)",
    OTHER_CATEGORIES: "Other",
    AUTH_EMAIL_IN_USE: "Email is already registered",
    AUTH_INVALID_CREDENTIALS: "Invalid email or password",
    TRANSACTION_INVALID_AMOUNT: "Amount must be greater than zero",
    TRANSACTION_CATEGORY_INVALID: "Invalid category",
    CATEGORY_NOT_FOUND: "Category not found",
    CATEGORY_NAME_REQUIRED: "Category name is required",
    CATEGORY_INVALID_COLOR: "Invalid color format",
    CATEGORY_IN_USE: "Category has transactions and cannot be deleted",
    CATEGORY_TYPE_LOCKED: "Cannot change category type when transactions exist",
    TRANSACTION_NOT_FOUND: "Transaction not found",
    INVALID_DATE_RANGE: "Invalid year or month"

  },
  pl: {
    login: "Logowanie", register: "Rejestracja", logout: "Wyloguj", email: "E-mail",
    password: "Hasło", income: "Przychody", expense: "Wydatki", balance: "Bilans",
    expenseBreakdown: "Struktura wydatków", noData: "Brak transakcji w tym okresie",
    addTransaction: "Nowa transakcja", save: "Zapisz", newCategory: "Nowa kategoria",
    transactions: "Transakcje", notePlaceholder: "Opis (opcjonalnie)",
    catPlaceholder: "Nazwa kategorii", ratesDate: "Kursy z", verifyCodeLabel: "6-cyfrowy kod", 
    verifyBtn: "Potwierdź", back: "Wstecz", verifyHintPrefix: "Kod wysłano na",
    AUTH_EMAIL_NOT_CONFIRMED: "E-mail nie został potwierdzony",
    AUTH_INVALID_VERIFICATION_CODE: "Nieprawidłowy lub wygasły kod", codeSentTo: "Kod wysłany na (sprawdź folder Spam, jeśli go nie ma)",
    OTHER_CATEGORIES: "Inne",
    AUTH_EMAIL_IN_USE: "Ten e-mail jest już zajęty",
    AUTH_INVALID_CREDENTIALS: "Nieprawidłowy e-mail lub hasło",
    TRANSACTION_INVALID_AMOUNT: "Kwota musi być większa od zera",
    TRANSACTION_CATEGORY_INVALID: "Nieprawidłowa kategoria",
    CATEGORY_NOT_FOUND: "Nie znaleziono kategorii",
    CATEGORY_NAME_REQUIRED: "Nazwa kategorii jest wymagana",
    CATEGORY_INVALID_COLOR: "Nieprawidłowy format koloru",
    CATEGORY_IN_USE: "Nie można usunąć kategorii z transakcjami",
    CATEGORY_TYPE_LOCKED: "Nie można zmienić typu kategorii z transakcjami",
    TRANSACTION_NOT_FOUND: "Nie znaleziono transakcji",
    INVALID_DATE_RANGE: "Nieprawidłowy rok lub miesiąc"

  },
  ru: {
    login: "Вход", register: "Регистрация", logout: "Выйти", email: "Почта",
    password: "Пароль", income: "Доходы", expense: "Расходы", balance: "Баланс",
    expenseBreakdown: "Структура расходов", noData: "Нет операций за этот период",
    addTransaction: "Новая операция", save: "Сохранить", newCategory: "Новая категория",
    transactions: "Операции", notePlaceholder: "Комментарий (необязательно)",
    catPlaceholder: "Название категории", ratesDate: "Курсы на", verifyCodeLabel: "6-значный код", 
    verifyBtn: "Подтвердить", back: "Назад", verifyHintPrefix: "Код отправлен на",
    AUTH_EMAIL_NOT_CONFIRMED: "Почта не подтверждена",
    AUTH_INVALID_VERIFICATION_CODE: "Неверный или просроченный код", codeSentTo: "Код отправлен на (проверьте папку «Спам», если письма нет)",
    OTHER_CATEGORIES: "Остальное",
    AUTH_EMAIL_IN_USE: "Эта почта уже занята",
    AUTH_INVALID_CREDENTIALS: "Неверная почта или пароль",
    TRANSACTION_INVALID_AMOUNT: "Сумма должна быть больше нуля",
    TRANSACTION_CATEGORY_INVALID: "Неверная категория",
    CATEGORY_NOT_FOUND: "Категория не найдена",
    CATEGORY_NAME_REQUIRED: "Введите название категории",
    CATEGORY_INVALID_COLOR: "Неверный формат цвета",
    CATEGORY_IN_USE: "Нельзя удалить категорию с операциями",
    CATEGORY_TYPE_LOCKED: "Нельзя менять тип категории с операциями",
    TRANSACTION_NOT_FOUND: "Операция не найдена",
    INVALID_DATE_RANGE: "Неверный год или месяц"

  }
};

let token = localStorage.getItem("sb_token") || "";
let authMode = "login";
let pendingVerificationEmail = "";
let categories = [];

// Detect browser language, fall back to English
const detectedLang = (navigator.language || "en").slice(0, 2).toLowerCase();
let currentLang = localStorage.getItem("sb_lang") || (I18N[detectedLang] ? detectedLang : "en");
let currentTheme = localStorage.getItem("sb_theme") || "dark";

const t = (key) => (I18N[currentLang] && I18N[currentLang][key]) || I18N.en[key] || key;

// Apply dark/light theme to page and save preference
function applyTheme(theme) {
  currentTheme = theme;
  document.documentElement.setAttribute("data-theme", theme);
  localStorage.setItem("sb_theme", theme);
}

function applyLang(lang) {
  currentLang = lang;
  localStorage.setItem("sb_lang", lang);
  document.getElementById("langSelect").value = lang;
  document.querySelectorAll("[data-i18n]").forEach((el) => {
    el.textContent = t(el.dataset.i18n);
  });
  document.querySelectorAll("[data-i18n-placeholder]").forEach((el) => {
    el.placeholder = t(el.dataset.i18nPlaceholder);
  });
  document.getElementById("authSubmitBtn").textContent = t(authMode);
}

// API fetch wrapper: adds auth token, handles 401 logout, translates error codes
async function apiFetch(url, options = {}) {
  const headers = { "Content-Type": "application/json", ...(options.headers || {}) };
  if (token) headers["Authorization"] = `Bearer ${token}`;

  const res = await fetch(url, { ...options, headers });
  if (res.status === 401 && token) {
    logout();
    throw new Error("Session expired");
  }
  if (res.status === 204) return null;

  const data = await res.json().catch(() => null);
  if (!res.ok) {
    const code = data && (data.code || data.Code);
    const msg = code ? t(code) : (data && (data.message || data.Message)) || "Error";
    const err = new Error(msg);
    err.code = code;
    err.status = res.status;
    throw err;
  }
  return data;
}

function setAuthMode(mode) {
  authMode = mode;
  document.getElementById("tabLogin").classList.toggle("active", mode === "login");
  document.getElementById("tabRegister").classList.toggle("active", mode === "register");
  document.getElementById("authSubmitBtn").textContent = t(mode);
  document.getElementById("authError").classList.add("hidden");
}

function showVerifyScreen(email) {
  pendingVerificationEmail = (email || "").trim();
  document.getElementById("authTabs").classList.add("hidden");
  document.getElementById("authForm").classList.add("hidden");
  document.getElementById("authError").classList.add("hidden");
  document.getElementById("verifyError").classList.add("hidden");
  document.getElementById("verifyCodeInput").value = "";
  document.getElementById("verifyHint").textContent = `${t("verifyHintPrefix")}: ${pendingVerificationEmail}`;
  document.getElementById("verifyForm").classList.remove("hidden");
}

function showAuthScreen() {
  pendingVerificationEmail = "";
  document.getElementById("verifyForm").classList.add("hidden");
  document.getElementById("verifyError").classList.add("hidden");
  document.getElementById("authTabs").classList.remove("hidden");
  document.getElementById("authForm").classList.remove("hidden");
}

function logout() {
  token = "";
  localStorage.removeItem("sb_token");
  document.getElementById("authSection").classList.remove("hidden");
  document.getElementById("appSection").classList.add("hidden");
  document.getElementById("logoutBtn").classList.add("hidden");
}

async function initDashboard() {
  document.getElementById("authSection").classList.add("hidden");
  document.getElementById("appSection").classList.remove("hidden");
  document.getElementById("logoutBtn").classList.remove("hidden");

  const now = new Date();
  const monthInput = document.getElementById("monthPicker");
  if (!monthInput.value) {
    monthInput.value = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, "0")}`;
  }
  document.getElementById("txDate").value = now.toISOString().slice(0, 10);

  await loadCategories();
  await refreshData();
}

async function loadCategories() {
  categories = await apiFetch("/api/Categories");
  const select = document.getElementById("txCategory");
  select.innerHTML = "";
  categories.forEach((c) => {
    const opt = document.createElement("option");
    opt.value = c.id;
    opt.textContent = `${c.name} (${c.type === 2 ? t("expense") : t("income")})`;
    select.appendChild(opt);
  });
}

async function refreshData() {
  const [yearStr, monthStr] = document.getElementById("monthPicker").value.split("-");
  const year = Number(yearStr);
  const month = Number(monthStr);
  const currency = Number(document.getElementById("reportCurrency").value);
  const curLabel = CURRENCY_NAMES[currency];

  const [report, allTx] = await Promise.all([
    apiFetch(`/api/Analytics/monthly?year=${year}&month=${month}&currency=${currency}`),
    apiFetch("/api/Transactions")
  ]);

  const expenseVal = report.totalExpanse ?? report.totalExpense ?? 0;
  document.getElementById("totalIncome").textContent = `${report.totalIncome.toFixed(2)} ${curLabel}`;
  document.getElementById("totalExpense").textContent = `${expenseVal.toFixed(2)} ${curLabel}`;
  document.getElementById("netBalance").textContent = `${report.netBalance.toFixed(2)} ${curLabel}`;
  const rateLabel = report.rateSource === "FALLBACK" ? "Offline rates" : `${t("ratesDate")}: ${report.rateDate.slice(0, 10)}`;
  document.getElementById("rateInfo").textContent = rateLabel;

  renderChart(report.expense || report.expenses || []);
  renderTransactions(allTx, year, month);
}

function renderChart(items) {
  const canvas = document.getElementById("expenseChart");
  const emptyMsg = document.getElementById("emptyChartMsg");
  const oldLegend = document.getElementById("chartLegend");
  if (oldLegend) oldLegend.remove();

  if (!items.length) {
    canvas.classList.add("hidden");
    emptyMsg.classList.remove("hidden");
    return;
  }

  canvas.classList.remove("hidden");
  emptyMsg.classList.add("hidden");

  const size = 220;
  canvas.width = size;
  canvas.height = size;
  canvas.style.display = "block";
  canvas.style.margin = "0 auto";
  const ctx = canvas.getContext("2d");
  const cx = size / 2;
  const cy = size / 2;
  const radius = 95;
  const innerRadius = 72;
  const total = items.reduce((sum, i) => sum + i.amount, 0) || 1;

  let startAngle = -Math.PI / 2;
  items.forEach((item) => {
    const sliceAngle = (item.amount / total) * Math.PI * 2;
    ctx.beginPath();
    ctx.moveTo(cx, cy);
    ctx.arc(cx, cy, radius, startAngle, startAngle + sliceAngle);
    ctx.closePath();
    ctx.fillStyle = item.color || "#3b82f6";
    ctx.fill();
    startAngle += sliceAngle;
  });

  ctx.beginPath();
  ctx.arc(cx, cy, innerRadius, 0, Math.PI * 2);
  ctx.fillStyle = getComputedStyle(document.documentElement).getPropertyValue("--surface").trim() || "#161b24";
  ctx.fill();

  const legend = document.createElement("div");
  legend.id = "chartLegend";
  legend.className = "stack";
  legend.style.marginTop = "12px";
  items.forEach((item) => {
    const label = item.name === "OTHER_CATEGORIES" ? t("OTHER_CATEGORIES") : item.name;
    const row = document.createElement("div");
    row.style.cssText = "display:flex;justify-content:space-between;align-items:center;font-size:13px;";
    row.innerHTML = `<span class="tx-meta"><span class="dot" style="background:${item.color || "#3b82f6"}"></span>${label}</span><span>${item.percentage}%</span>`;
    legend.appendChild(row);
  });
  canvas.parentElement.appendChild(legend);
}

function renderTransactions(allTx, year, month) {
  const list = document.getElementById("txList");
  list.innerHTML = "";

  const filtered = allTx
    .filter((tx) => {
      const d = new Date(tx.date);
      return d.getUTCFullYear() === year && d.getUTCMonth() + 1 === month;
    })
    .sort((a, b) => new Date(b.date) - new Date(a.date));

  filtered.forEach((tx) => {
    const li = document.createElement("li");
    li.className = "tx-item";
    const cat = tx.category || categories.find((c) => c.id === tx.categoryId) || { name: "?", color: "#888", type: 0 };
    const sign = cat.type === 1 ? "+" : "-";
    const cls = cat.type === 1 ? "num-positive" : "num-negative";

    li.innerHTML = `
      <div class="tx-meta">
        <span class="dot" style="background:${cat.color}"></span>
        <div>
          <div>${cat.name}${tx.note ? ` — <span class="muted">${tx.note}</span>` : ""}</div>
          <div class="muted">${tx.date.slice(0, 10)}</div>
        </div>
      </div>
      <div class="tx-right">
        <strong class="${cls}">${sign}${tx.amount.toFixed(2)} ${CURRENCY_NAMES[tx.currency]}</strong>
        <button type="button" class="btn-del" data-id="${tx.id}">✕</button>
      </div>
    `;
    list.appendChild(li);
  });
}

document.addEventListener("DOMContentLoaded", () => {
  applyTheme(currentTheme);
  applyLang(currentLang);
 document.getElementById("themeBtn").addEventListener("click", () => {
    applyTheme(currentTheme === "dark" ? "light" : "dark");
    if (token) refreshData();
  });

  document.getElementById("langSelect").addEventListener("change", (e) => {
    applyLang(e.target.value);
    if (token) {
      loadCategories().then(refreshData);
    }
  });

  document.getElementById("tabLogin").addEventListener("click", () => setAuthMode("login"));
  document.getElementById("tabRegister").addEventListener("click", () => setAuthMode("register"));
  document.getElementById("logoutBtn").addEventListener("click", logout);

  document.getElementById("authForm").addEventListener("submit", async (e) => {
    e.preventDefault();
    const errEl = document.getElementById("authError");
    errEl.classList.add("hidden");
    try {
      const email = document.getElementById("authEmail").value;
      const password = document.getElementById("authPassword").value;
      const data = await apiFetch(`/api/Auth/${authMode}`, {
        method: "POST",
        body: JSON.stringify({ email, password })
      });
      
      if (data && data.requiresVerification) 
        {
          showVerifyScreen(data.email || email);
          return;
        }

      token = data.token || data.Token;
      localStorage.setItem("sb_token", token);
      await initDashboard();
    } catch (err) {
      if (err.code === "AUTH_EMAIL_NOT_CONFIRMED") 
        {
          showVerifyScreen(email);
          return;
        }

      errEl.textContent = err.message;
      errEl.classList.remove("hidden");
    }
  });

  document.getElementById("monthPicker").addEventListener("change", refreshData);
  document.getElementById("reportCurrency").addEventListener("change", refreshData);

  document.getElementById("txForm").addEventListener("submit", async (e) => {
    e.preventDefault();
    const errEl = document.getElementById("txError");
    errEl.classList.add("hidden");
    try {
      await apiFetch("/api/Transactions", {
        method: "POST",
        body: JSON.stringify({
          amount: Number(document.getElementById("txAmount").value),
          currency: Number(document.getElementById("txCurrency").value),
          categoryId: Number(document.getElementById("txCategory").value),
          date: new Date(document.getElementById("txDate").value).toISOString(),
          note: document.getElementById("txDesc").value || null
        })
      });
      document.getElementById("txAmount").value = "";
      document.getElementById("txDesc").value = "";
      await refreshData();
    } catch (err) {
      errEl.textContent = err.message;
      errEl.classList.remove("hidden");
    }
  });

  document.getElementById("catForm").addEventListener("submit", async (e) => {
    e.preventDefault();
    await apiFetch("/api/Categories", {
      method: "POST",
      body: JSON.stringify({
        name: document.getElementById("catName").value,
        type: Number(document.getElementById("catType").value),
        color: document.getElementById("catColor").value
      })
    });
    document.getElementById("catName").value = "";
    await loadCategories();
  });

  document.getElementById("txList").addEventListener("click", async (e) => {
    const btn = e.target.closest(".btn-del");
    if (!btn) return;
    await apiFetch(`/api/Transactions/${btn.dataset.id}`, { method: "DELETE" });
    await refreshData();
  });

  document.getElementById("verifyBackBtn").addEventListener("click", showAuthScreen);

document.getElementById("verifyForm").addEventListener("submit", async (e) => {
  e.preventDefault();
  const errEl = document.getElementById("verifyError");
  errEl.classList.add("hidden");
  try {
    const code = document.getElementById("verifyCodeInput").value.trim();
    const data = await apiFetch("/api/Auth/verify-email", {
      method: "POST",
      body: JSON.stringify({ email: pendingVerificationEmail, code })
    });
    token = data.token || data.Token;
    localStorage.setItem("sb_token", token);
    showAuthScreen();
    await initDashboard();
  } catch (err) {
    errEl.textContent = err.message;
    errEl.classList.remove("hidden");
  }
});
  if (token) initDashboard();
});