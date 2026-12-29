<div align="center">

[![مُعتّم، تحكّم في سطوع الشاشة من شريط المهام](docs/cover-ar.png)](https://github.com/Bakrmurshid/Muattim/releases/latest/download/Muattim.exe)

[![تنزيل أحدث إصدار](https://img.shields.io/github/v/release/Bakrmurshid/Muattim?label=%D8%AA%D9%86%D8%B2%D9%8A%D9%84&color=0879cc)](https://github.com/Bakrmurshid/Muattim/releases/latest/download/Muattim.exe) [![عدد التنزيلات](https://img.shields.io/github/downloads/Bakrmurshid/Muattim/total?label=%D8%A7%D9%84%D8%AA%D9%86%D8%B2%D9%8A%D9%84%D8%A7%D8%AA&color=008990)](https://github.com/Bakrmurshid/Muattim/releases) [![Windows 11](https://img.shields.io/badge/Windows-11-1475ba)](#التوافق) [![MIT](https://img.shields.io/badge/%D8%A7%D9%84%D8%AA%D8%B1%D8%AE%D9%8A%D8%B5-MIT-659800)](LICENSE) [![حالة البناء](https://img.shields.io/github/actions/workflow/status/Bakrmurshid/Muattim/build.yml?branch=main&label=%D8%A7%D9%84%D8%A8%D9%86%D8%A7%D8%A1)](https://github.com/Bakrmurshid/Muattim/actions/workflows/build.yml)

**[تنزيل مُعتّم لويندوز](https://github.com/Bakrmurshid/Muattim/releases/latest/download/Muattim.exe)** · [English](README.md)

</div>

<div dir="rtl">

## كيف يعمل مُعتّم؟

إذا بقيت الشاشة ساطعة عند 0%، اسحب المؤشر إلى ما دون الصفر. يضيف مُعتّم طبقة تعتيم تصل إلى 95%، ويزيلها عند رفع سطوع ويندوز فوق الصفر.

## طريقة الاستخدام

1. احفظ **Muattim.exe** في مجلد ثابت وشغّله مباشرة. الإصدار الأول غير موقّع رقميًا.
2. مرّر الماوس فوق رمز الشمس، ثم اختر **Settings** واضغط **العربية**.
3. غيّر السطوع بعجلة الماوس أو اسحب المؤشر على شريط المهام لتغيير مكانه.
4. انقر مرتين لإلغاء التعتيم، أو انقر بزر الماوس الأيمن لتثبيت المؤشر أو الخروج.

يعمل مُعتّم عند تسجيل الدخول. عطّل هذا الخيار من الإعدادات قبل نقل الملف أو حذفه.

<details>
<summary>عرض الإعدادات</summary>

<img src="docs/settings-ar.png" alt="إعدادات مُعتّم بالعربية" width="320">

</details>

## التوافق

اختبرنا مُعتّم على شاشة حاسوب محمول داخلية بنظام ويندوز 11. يتطلب ‎.NET Framework 4.x وشاشة تدعم ضبط السطوع عبر WMI. تغطي طبقة التعتيم جميع الشاشات المتصلة.

## بناء التطبيق

شغّل `./build.ps1` في PowerShell على ويندوز 64 بت مع مترجم ‎.NET Framework 4.x لإنشاء ملف `Muattim.exe`.

[ترخيص MIT](LICENSE) © 2026 Bakr

</div>
