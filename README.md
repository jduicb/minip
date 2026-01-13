# 📦 Minip - מערכת ניהול משלוחים

מערכת לניהול חברת משלוחים: שליחים, הזמנות ומשלוחים.  
**C# .NET 8 | WPF | N-Tier Architecture**

---

## 🎯 תיאור המערכת

המערכת מאפשרת ניהול מלא של תהליך המשלוחים עם שני סוגי משתמשים:

| תפקיד | יכולות |
|-------|--------|
| **מנהל (Admin)** | ניהול שליחים והזמנות, צפייה בסטטיסטיקות, איפוס מערכת |
| **שליח (Courier)** | קבלת משימות, עדכון סטטוס משלוח, צפייה בהיסטוריה |

---

## 🏗 ארכיטקטורה

```
┌─────────────────────────────────────┐
│         PL (WPF Application)        │
│    Admin │ Courier │ Order Views    │
└───────────────────┬─────────────────┘
                    │
┌───────────────────▼─────────────────┐
│       BL (Business Logic Layer)     │
│  AdminManager │ CourierManager │    │
│  OrderManager │ DeliveryManager     │
└───────────────────┬─────────────────┘
                    │
┌───────────────────▼─────────────────┐
│    DalFacade (Interfaces + DO/BO)   │
└───────────────────┬─────────────────┘
           ┌────────┴────────┐
           ▼                 ▼
    ┌─────────────┐   ┌─────────────┐
    │   DalList   │   │   DalXml    │
    │ (In-Memory) │   │ (XML Files) │
    └─────────────┘   └─────────────┘
```

---

## 📊 ישויות עיקריות

| ישות | תיאור |
|------|-------|
| **Courier** | שליח: שם, טלפון, רכב, סטטוס פעילות |
| **Order** | הזמנה: כתובת, לקוח, משקל, שבריריות |
| **Delivery** | משלוח: קישור הזמנה-שליח, זמנים, מרחק, סטטוס |

---

## ✨ יכולות מרכזיות

### לוגיקה עסקית
- **חישוב סטטוס אוטומטי** – לפי היסטוריית המשלוח (Open ← InTreatment ← Supplied/Late) 
- **שיוך שליח אופטימלי** – חישוב מרחק בנוסחת Haversine
- **סינון ומיון חכם** – לפי סטטוס, עדיפות וסיכון

### ממשק משתמש
- **עדכונים בזמן אמת** – Observer Pattern בין חלונות
- **הרשאות לפי תפקיד** – תפריטים שונים ל-Admin ו-Courier
- **סימולטור** – תשתית ל-Threads ושעון מערכת

---

## 🛠 Design Patterns

| Pattern | שימוש |
|---------|-------|
| **N-Tier** | הפרדת שכבות PL/BL/DAL |
| **Singleton** | Factory ל-BL ו-DAL |
| **Facade** | ממשק אחיד ל-Business Logic |
| **Observer** | עדכון אוטומטי של UI |
| **Abstract Factory** | בחירה בין DalList/DalXml |

---

## 🔧 תוספות שבוצעו (עם קישור לשורות וניקוד)

* בדיקת קלט (TryParse) — שימוש נכון ומלא ב-TryParse בתוכניות בדיקה (DalTest/BlTest) — ניקוד: 1 — הערה: וודא שבדקת את הערך המוחזר (הבוליאני).
  <a href="https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/LoginWindow.xaml.cs#L90-L94">LoginWindow.xaml.cs#L90-L94</a>

* סיסמה לישות — הוספת מאפיין סיסמה ב-DO של Courier (Password) — ניקוד: 2.
  <a href="https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/DalFacade/DO/Courier.cs#L34-L37">Courier.cs#L34-L37</a>

* Singleton (DAL) — DalList ו-DalXml כ-Singleton, Thread-Safe ועם Lazy initialization — ניקוד כולל: 2 — הערה: איחדתי את שתי ההטמעות לסעיף אחד.
  <a href="https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/DalList/DalList.cs#L18-L31">DalList.cs#L18-L31</a>
  <a href="https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/DalXml/DalXml.cs#L13-L27">DalXml.cs#L13-L27</a>

* Attached Property — שימוש בתכונות מצורפות (Attached Properties) לקישור PasswordBox/Binding — ניקוד: 1.
  <a href="https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/PasswordBoxHelper.cs#L10-L54">PasswordBoxHelper.cs#L10-L54</a>

* Grouping — קיבוץ רשימות (Grouping) לפי תכונה (DeliveryType) במסך ניהול שליחים — ניקוד: 2.
  <a href="https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Courier/CourierListWindow.xaml#L18-L22">CourierListWindow.xaml#L18-L22</a>

* Converter לוגי (כפתור) — כפתור שמופיע/מופעל רק כשניתן לבצע את הפעולה (השתמש ב-Converter להנגיש/להשבית) — ניקוד: 2 — הערה: אם הקונברטר משבית/מסתיר כפתור השתמש בניסוח זה.
  <a href="https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Converters.cs#L325-L367">Converters.cs#L325-L367</a>
  <a href="https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Courier/CourierListWindow.xaml#L157-L171">CourierListWindow.xaml#L157-L171</a>

* Converter ויזואלי — תצוגה גרפית אינטראקטיבית (שינוי צבעים/סטייל לפי מצב) — ניקוד: 1.
  <a href="https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Converters.cs#L369-L415">Converters.cs#L369-L415</a>
  <a href="https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Courier/CourierListWindow.xaml#L110-L115">CourierListWindow.xaml#L110-L115</a>

* Enter Key — מקש ENTER המדמה לחיצה על כפתור (IsDefault=True) — ניקוד: 1.
  <a href="https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Order/OrderWindow.xaml#L198-L203">OrderWindow.xaml#L198-L203</a>

* Validation Template — ולידציה משולבת ב-Binding + שימוש ב-Triggers לשגיאות — ניקוד: 2 — הערה: כאן משולבים שני מרכיבים (ולידציה = 1 נק', טריגרים = 1 נק').
  <a href="https://github.com/jduicb/minip/blob/3d67e2a6618f6e60a9d61c3402b5218fa7dc11b9/PL/Admin/AdminMainWindow.xaml#L18-L41">AdminMainWindow.xaml#L18-L41</a>

* חריגת כתובת — טיפול בתצוגת סיבת כישלון בחישוב/גאוקוד כתובת (רשת/כתובת שגויה) — ניקוד: 2.
  <a href="https://github.com/jduicb/minip/blob/1c64fba6adcb1233ea30ecc9f066bf2e0c2c59a2/BL/Helpers/Tools.cs#L1-L78">Tools.cs#L1-L78</a>

---

## 🚀 התקנה והרצה

### דרישות
- Visual Studio 2022
- .NET 8.0 SDK

### הרצה
```bash
git clone https://github.com/jduicb/minip.git
```
1. פתח את `minip.sln`
2. הגדר את `PL` כ-Startup Project
3. Build & Run

### הגדרות
- קבצי XML נשמרים בנתיב יחסי `../xml/` (יחסית לתיקיית ה-bin של הפרויקט)
- מעבר בין DalList ל-DalXml דרך Factory

---

## 🧪 בדיקות

| פרויקט | תיאור |
|--------|-------|
| `DalTest` | בדיקות CRUD לשכבת הנתונים |
| `BlTest` | בדיקות לוגיקה עסקית |

---

## 📁 מבנה הפרויקט

```
minip/
├── PL/           # WPF UI (Admin, Courier, Order views)
├── BL/           # Business Logic + BO entities
├── DalFacade/    # Interfaces + DO entities
├── DalList/      # In-memory implementation
├── DalXml/       # XML persistence
├── DalTest/      # DAL tests
├── BlTest/       # BL tests
└── xml/          # Data files
```

---

> 📚 **פרויקט קורס**: מבוא לניתוח מערכות ופיתוח .NET

```