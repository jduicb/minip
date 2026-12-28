<h1 align="center">📦 Minip</h1>

<p align="center" dir="rtl">
  <strong>מערכת לניהול משלוחים ב־Windows</strong><br>
  מעקב אחר הזמנות, עבודה עם שליחים והדמיית יום עבודה בקצב מואץ
</p>

<p align="center">
  <code>C#</code> · <code>.NET 8</code> · <code>WPF</code> · <code>XML</code>
</p>

<div align="center" dir="rtl">

[הרצה ראשונה](#הרצה-ראשונה) · [מסירה לדוגמה](#מסירה-לדוגמה) · [סימולטור](#סימולטור) · [מבנה הפרויקט](#מבנה-הפרויקט) · [תוספות הקורס](#תוספות-הקורס)

</div>

<div dir="rtl">

## מה קורה להזמנה בדרך ללקוח?

**המנהל** רואה כמה הזמנות עדיין פתוחות, כמה כבר בדרך ואילו מהן בסכנת איחור. לחיצה כפולה על שורה ב־**Order Status Summary** פותחת את רשימת ההזמנות המתאימות.

**השליח** רואה את ההזמנות הפתוחות בטווח שלו, את המרחק האווירי לכל כתובת ואת הזמן שנותר למסירה. הוא יכול לבחור הזמנה אחת בכל פעם, לאשר מסירה ולצפות בהיסטוריית המשלוחים שלו.

**הזמנה אחת יכולה לכלול כמה ניסיונות מסירה.** כל ניסיון נשמר כמשלוח נפרד. אם השליח לא מצא את הלקוח, הניסיון נשמר בהיסטוריה וההזמנה נפתחת שוב. אם הלקוח סירב לקבל אותה, ההזמנה נסגרת במצב `Refused`.

<div dir="ltr" align="center">

```mermaid
flowchart LR
    O["Open"] -->|"בחירת הזמנה"| T["InTreatment"]
    T -->|"נמסרה"| S["Supplied"]
    T -->|"הלקוח סירב"| R["Refused"]
    T -->|"ניסיון מסירה נכשל"| O
    O -->|"ביטול"| C["Cancelled"]
    T -->|"ביטול"| C
```

</div>

### איך מזהים איחור?

המערכת עוקבת בנפרד אחרי מצב ההזמנה ואחרי העמידה בזמנים. כך תיראה הזמנה שמועד המסירה שלה הוא 14:00, עם התראה של 15 דקות מראש.

| שעה | מה קרה | מצב ההזמנה | עמידה בזמנים |
| --- | --- | --- | --- |
| 13:30 | השליח לקח את ההזמנה | בטיפול · `InTreatment` | בזמן · `OnTime` |
| 13:45 | נותרו 15 דקות למסירה | בטיפול · `InTreatment` | בסיכון · `InRisk` |
| 14:05 | השליח אישר מסירה | נמסרה · `Supplied` | באיחור · `Late` |

## הרצה ראשונה

במחשב Windows התקינו את **Visual Studio 2022** עם הרכיב **<span dir="ltr">.NET desktop development</span>** ואת **<span dir="ltr">.NET 8 SDK</span>**.

<div dir="ltr">

```powershell
git clone https://github.com/jduicb/minip.git
cd minip
```

</div>

1. פתחו את [minip.sln](minip.sln) ב־Visual Studio.
2. ב־**Solution Explorer** לחצו לחיצה ימנית על **PL** ובחרו **Set as Startup Project**.
3. לחיפוש כתובות ולחישוב מסלולים נדרשים חיבור לאינטרנט ומפתח **LocationIQ** תקף. הגדירו מפתח משלכם בקבוע `API_KEY` בעותק המקומי של [Tools.cs](BL/Helpers/Tools.cs). אל תעלו את המפתח ל־Git.
4. בחרו **Build Solution** ולחצו על `F5`. ייפתח מסך הכניסה.
5. היכנסו כמנהל עם פרטי ההדגמה שמוגדרים בשדות `ManagerId` ו־`ManagerPassword` בקובץ [data-config.xml](xml/data-config.xml).

> **לפני אתחול הנתונים**
>
> הפרויקט כבר כולל נתוני דוגמה. אם שיניתם אותם, גבו את תיקיית `xml` לפני האתחול. לחיצה על **Initialize Database** מחליפה את כל הנתונים בנתוני דוגמה חדשים. לחיצה על **Reset Database** מרוקנת את המאגר ומאפסת את ההגדרות.

## מסירה לדוגמה

השאירו את הסימולטור כבוי ופתחו את מסך המנהל. חלון הכניסה נשאר פתוח ומאפשר להתחבר במקביל כשליח.

1. **אתרו שליח פנוי.** ב־**Manage Couriers** חפשו שליח פעיל שעמודת **Current Order** שלו ריקה. העתיקו את המזהה מעמודת **ID**.
2. **בחרו הזמנה.** התחברו כשליח בחלון הכניסה. ברשימת **Available Orders** סמנו הזמנה ולחצו על **Select Order**. ודאו שמספר ההזמנה וכתובת הלקוח מופיעים ב־**Current Delivery**.
3. **אשרו מסירה.** לחצו על **Complete Delivery** ואשרו. ההזמנה תעבור למצב `Supplied` והשליח יוכל לבחור הזמנה נוספת.
4. **בדקו את התוצאה.** פתחו את **View History** ואתרו את מספר ההזמנה. בשורה שלה יופיעו שעת ההתחלה, משך המשלוח ותוצאת המסירה.

<details>
<summary><strong>למה אי אפשר לבחור הזמנה שמופיעה ברשימה?</strong></summary>

הרשימה מסוננת לפי מרחק אווירי. בזמן הבחירה המערכת בודקת גם את אורך המסלול מול מגבלות המרחק של השליח והחברה. כשאין מסלול זמין ויש קואורדינטות תקינות, היא משתמשת באומדן של פי 1.3 מהמרחק האווירי.

למשל, הזמנה במרחק אווירי של 8 ק״מ תופיע ברשימה של שליח שהטווח שלו הוא 10 ק״מ. אם אורך המסלול הוא 11 ק״מ, המערכת תדחה את הבחירה.

</details>

## סימולטור

במסך המנהל, תחת **Simulator Control**, הזינו `5` בשדה **Interval (minutes)** ולחצו על **Start Simulator**. שעון המערכת יתקדם בחמש דקות בכל שנייה בקירוב. הסימולטור מדמה יצירת הזמנות, שיוך לשליחים פנויים וסיום משלוחים.

אפשר לעקוב אחר השינויים בטבלת הסיכום. כדי לחזור לבחירה ידנית של הזמנות או לאתחל את המאגר, לחצו על **Stop Simulator**.

## מבנה הפרויקט

| שכבה | תפקיד | נקודת כניסה בקוד |
| --- | --- | --- |
| תצוגה · PL | חלונות ה־WPF של המנהל והשליח מתעדכנים דרך מנגנון `Observer` כשהנתונים משתנים. | [מסך הכניסה](PL/LoginWindow.xaml) · [מסך המנהל](PL/Admin/AdminMainWindow.xaml) · [מסך השליח](PL/Courier/CourierMainWindow.xaml) |
| לוגיקה עסקית · BL | הממשק `IBl` מרכז את שירותי הניהול, השליחים וההזמנות. כאן נבדק אם שליח יכול לקחת הזמנה וכאן מחושב מצבה. | [IBl](BL/BlApi/IBl.cs) · [OrderManager](BL/Helpers/OrderManager.cs) · [AdminManager](BL/Helpers/AdminManager.cs) |
| גישה לנתונים · DAL | המחלקה `Factory` בוחרת מימוש של `IDal` לפי קובץ ההגדרות. המופע נוצר בשימוש הראשון. | [IDal](DalFacade/DalApi/IDal.cs) · [Factory](DalFacade/DalApi/Factory.cs) · [DalXml](DalXml/DalXml.cs) · [DalList](DalList/DalList.cs) |

### אחסון ובדיקות

ברירת המחדל היא `DalXml`. הנתונים נשמרים בקובצי XML בין הפעלות. כדי להתנסות בזיכרון בלבד, שנו את ערך התג `<dal>` מ־`xml` ל־`list` בקובץ [dal-config.xml](xml/dal-config.xml) והפעילו מחדש. במצב זה נתוני ההדגמה נשמרים רק כל עוד התוכנית פועלת.

אם קובץ ההגדרות לא נמצא, ודאו שתיקיית העבודה היא `bin` שבשורש הפרויקט. הנתיב `..\xml\dal-config.xml` מחושב ביחס לתיקיית העבודה.

אפשר להריץ גם שתי תוכניות מסוף דרך **Set as Startup Project**. ב־[DalTest](DalTest/Program.cs) בודקים פעולות יצירה, קריאה, עדכון ומחיקה ישירות בשכבת הנתונים. ב־[BlTest](BlTest/Program.cs) בודקים את כללי המערכת דרך הממשק העסקי.

## תוספות הקורס

פרויקט הקורס **מבוא לניתוח מערכות ופיתוח <span dir="ltr">.NET</span>** כולל עשר תוספות בהיקף של **15 נקודות** לפי הפירוט המקורי. הקישורים מובילים ישירות לשורות המימוש.

| תוספת | נקודות | מימוש |
| --- | :---: | --- |
| בדיקת קלט מספרי באמצעות `TryParse` בתוכניות הבדיקה | 1 | [DalTest][dal-input] · [BlTest][bl-input] |
| שמירת שדה סיסמה בישות השליח | 2 | [Courier][courier-password] |
| מימוש `Singleton` ב־`DalList` באמצעות `Lazy<T>` | 1 | [DalList][list-singleton] |
| מימוש `Singleton` ב־`DalXml` באמצעות `Lazy<T>` | 1 | [DalXml][xml-singleton] |
| קישור `PasswordBox` באמצעות תכונה מצורפת | 1 | [הגדרת התכונה][password-helper] · [שימוש במסך הכניסה][password-binding] |
| קיבוץ שליחים לפי אמצעי תחבורה | 2 | [הגדרת הקבוצות][grouping] · [הצגת הקבוצות][group-view] |
| השבתת כפתור המחיקה לשליח עם הזמנה פעילה או מסירות קודמות | 2 | [בדיקת התנאים][can-delete] · [קישור לכפתור][delete-button] |
| צביעת אמצעי התחבורה ברשימת השליחים | 2 | [בחירת הצבע][color-converter] · [תצוגת התא][color-cell] |
| שמירת הזמנה בלחיצה על `Enter` | 1 | [כפתור ברירת המחדל][enter] |
| אימות קלט בהגדרות המנהל והדגשת שדות שגויים | 2 | [כלל אימות][validation] · [הצגת השגיאה][error-style] |

</div>

[dal-input]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/DalTest/Program.cs#L544-L556
[bl-input]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/BlTest/Program.cs#L809-L819
[courier-password]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/DalFacade/DO/Courier.cs#L35-L38
[list-singleton]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/DalList/DalList.cs#L19-L26
[xml-singleton]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/DalXml/DalXml.cs#L16-L23
[password-helper]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/PL/PasswordBoxHelper.cs#L11-L76
[password-binding]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/PL/LoginWindow.xaml#L59-L62
[grouping]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/PL/Courier/CourierListWindow.xaml#L19-L23
[group-view]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/PL/Courier/CourierListWindow.xaml#L76-L101
[can-delete]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/PL/Converters.cs#L350-L357
[delete-button]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/PL/Courier/CourierListWindow.xaml#L161-L172
[color-converter]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/PL/Converters.cs#L394-L408
[color-cell]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/PL/Courier/CourierListWindow.xaml#L110-L117
[enter]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/PL/Order/OrderWindow.xaml#L200-L203
[validation]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/PL/Admin/AdminMainWindow.xaml#L189-L201
[error-style]: https://github.com/jduicb/minip/blob/ab9ca440987408b9a5639dc10e79a2d544396c02/PL/Admin/AdminMainWindow.xaml#L19-L46
