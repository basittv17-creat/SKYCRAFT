# 01 — SKYCRAFT Master Command
## Master Technical Direction, Android Compatibility & Adaptive Performance Charter

**Project:** SKYCRAFT — Level 01: The First Flight  
**Phase:** SOURCE ONLY • main

**Android application ID:** `skycraft.com`    
**Repository:** basittv17-creat/SKYCRAFT  
**Document version:** 2.2 · [کوڈنگ اصول](#coding) · [پیش رفت](#ledger) · [آزاد دنیا](#world) · 2026-12-31 · [مکمل مہم، نقشے اور تصویری خاکے](#campaign)  
**Companion:** [PLAN.md](PLAN.md)

<a name="coding"></a>

## کوڈنگ کا حتمی طریقۂ کار • 2.2

**موجودہ حالت** — منصوبہ اور سورس رجسٹر • 143/144 یعنی 99.31% • آخری S079 • اگلا S080 • [رجسٹر](#ledger)

### ہر نشست کا اصول

1. صرف `basittv17-creat/SKYCRAFT` کی `main` پر کام کریں۔ کوئی دوسری برانچ، فورک، پل ریکویسٹ، ٹیگ، ریلیز یا فورس پُش نہیں۔ ہر نشست میں تازہ ماسٹر، PLAN، متعلقہ سورس اور موجودہ main کی تاریخ پڑھیں۔ چیٹ کی یادداشت پر انحصار نہ کریں۔
2. **صرف سورس اور اسی ماسٹر کا پیش رفت والا حصہ** پُش کریں۔ کوئی بلڈ، کمپائل، گیم رن، ایڈیٹر لانچ، ٹیسٹ، ٹیسٹ فائل، خودکار جانچ، بینچ مارک، ورک فلو، CI، APK، AAB، بائنری یا تعیناتی نہیں۔ نئی خودکار کارروائی نظر آئے تو اسے چلانے والا پُش نہ کریں۔ غیر متعلقہ کام محفوظ رکھیں۔ پہلے کی تمام متضاد ہدایات پر یہ فیصلہ مقدم ہے۔
3. ایک وقت میں ایک ID لیں۔ اس کی متعلقہ ڈیزائن تفصیل، پوسٹر، سابقہ انحصار اور باقی کوڈ پڑھیں۔ ایک ID کی تبدیلی کئی متعلقہ سورس فائلوں پر مشتمل ہو سکتی ہے۔ ادھورا کام الگ نشاندہی کے ساتھ محفوظ کریں، اسے نمبر نہ دیں۔ خالی فنکشن، صرف عنوان، فرضی ڈیٹا، ڈیزائن یا الگ پڑا غیر مربوط فیچر مکمل شمار نہیں ہوتا۔
4. اسی ایک کمیٹ میں سورس، قطار کا درجہ، فائل کے راستے، باقی ذیلی کام، اوپر کا خلاصہ اور اگلی ID لکھیں۔ پیغام میں منفرد کلید مثلاً `SKY-S001-r01` اور اصل کام لکھیں۔ رجسٹر میں یہی کلید درج کریں۔ اپنے ہی کمیٹ کا فرضی SHA مت لکھیں۔ اصل SHA پُش کے جواب اور تاریخ سے ملے گا اور اگلی تبدیلی پر پچھلی قطار میں درج کیا جا سکتا ہے۔
5. صرف پہلے پڑھی ہوئی main کی حالت کے مقابل براہ راست محفوظ پُش کریں۔ اگر main آگے بڑھ گئی ہو تو تازہ دستاویز اور متعلقہ سورس دوبارہ پڑھ کر اختلاف محفوظ طریقے سے ملائیں۔ ناکام پُش پر فیصد نہ بڑھائیں۔ GitHub کی رسید اور main پر فائل کے اندراج سے ہی پُش کی خبر دیں۔ یہ صرف ریکارڈ پڑھنا ہے۔ گیم یا کوئی جانچ نہ چلائیں۔
6. ہر پُش کا کام، متعلقہ فائلیں، کمیٹ کی منفرد کلید، پُش شدہ تعداد، فیصد، باقی تعداد، اگلا کام اور «بلڈ اور ٹیسٹ نہیں چلائے گئے» اسی ماسٹر کے رجسٹر میں محفوظ کریں۔ معمول کی گفتگو، ہر پُش کی چیٹ رپورٹ اور اختیاری نوٹیفکیشن نہ دیں۔ رکاوٹ پر مختصر غیر حساس وجہ رجسٹر میں لکھ کر قطار ادھوری رکھیں؛ اگلی نشست وہیں سے شروع ہو۔ پہلے والا کام دوبارہ شمار نہ کریں۔
7. پس منظر کی خودکار نشستیں صرف مجاز رسائی اور دستیاب استعمال کی حد کے اندر چلیں۔ اگر کوئی موجودہ نشست کام کر رہی ہو، استعمال کی حد ختم ہو یا رسائی عارضی طور پر دستیاب نہ ہو تو اس نشست کو چھوڑیں اور اگلی مجاز نشست میں تازہ main سے شروع کریں۔ 144/144 قطاریں حقیقتاً مکمل ہونے پر مزید تبدیلیاں نہ کریں اور دستیاب شیڈول کو بند یا غیر فعال کریں جہاں اختیار ہو۔ یہ ہدایت خود کوئی شیڈول تخلیق نہیں کرتی۔
8. رازداری: کبھی ٹوکن، پاس ورڈ، نجی کلید، تصدیقی یا سیشن معلومات، نجی کنکشن کی تفصیل یا حساس لاگز چیٹ، پبلک سورس، رجسٹر یا کمیٹ میں درج نہ کریں۔ لازم وارننگ یا منظوری کو نہ دبائیں اور نہ نظرانداز کریں۔

### پیش رفت کا حساب

144 برابر اکائیاں ہیں۔ 80 بنیادی نظام اور مناظر، 48 انفرادی تعلیمی پرزے اور 16 زبانیں۔ **فیصد = main پر مکمل منفرد قطاریں × 100 ÷ 144**۔ صرف دکھاتے وقت دو اعشاریوں تک گول کریں۔ پہلی قطار 0.69%، 72 قطاریں 50%، تمام 144 قطاریں 100%۔ یہ سورس کی فہرست کا تناسب ہے۔ محنت کے گھنٹے، کارکردگی، خرابیوں سے پاک ہونے یا اسٹور پر اشاعت کا پیمانہ الگ ہے۔ کوئی قطار دوبارہ کھلے تو شمار سے نکالیں۔ اضافی اصلاح کو نئی اکائی نہ بنائیں۔ نئی لازمی ضرورت پر مالک کی منظوری سے کل تعداد اور سابقہ تناسب کی تبدیلی درج کریں۔

**دائرہ** — پہلی ریلیز کی چھ آزاد دنیائیں، بارہ سرگرمیاں، پوری پہلی کہانی، پانچ تصوری پوسٹروں کے متعلقہ مناظر، تمام سسٹم اور ترجمے۔ 02 تا 04 کی مجوزہ اضافی مہمات، اسٹور کی حقیقی تصاویر اور اشاعت الگ ہیں۔ پہلی ریلیز کے 100% کو ان اضافی مہمات کی تکمیل نہ کہیں۔

**ترتیب** — S001–S056، پھر S057–S068 کی مشترکہ منطق، پھر P-A01 سے P-H06، پھر S069–S076 اور تمام L قطاریں، آخر میں S077–S080 کا مکمل ربط۔ مشترکہ نظام پہلے تیار ہونے پر بھی اس سے بننے والی ہر چیز کی الگ قطار باقی رہے گی۔ یہ تعمیر کی ترتیب ہے۔ کھلاڑی کسی بھی ترتیب سے پرزے حاصل کر سکتا ہے۔

### تمام مناظر سورس سے

- Unity کے لیے C#، ضرورت کے مطابق ShaderLab/HLSL۔ ترتیب، متن، نقشے اور مواد کی تعریفیں سورس میں ہوں۔ گیم میں PNG، JPG، WebP، SVG فائل، تصویر کی چھپی Base64 نقل، درآمد شدہ ٹیکسچر، 3D ماڈل، تیار اینیمیشن، ریکارڈ شدہ آڈیو یا ویڈیو شامل نہ کریں۔ پرانے پانچ PNG صرف GitHub کی دستاویزات میں رہیں گے۔ انہیں لوڈ، پیکیج، ٹریس یا پکسل ڈیٹا کے طور پر شامل نہ کریں۔
- چہرے، بال، انگلیاں، لباس، ہاتھوں کی گرفت اور تاثرات کے لیے قابلِ تبدیلی خم، سطحیں، جوڑ اور کوڈ سے حرکت۔ عمارات کے لیے مشترکہ چھت، دروازہ، کھڑکی، کالم اور علاقائی نقش۔ زمین کے لیے مستقل عددی بیج، بلندی، ساحل اور پگڈنڈیاں۔ ایک جیسی دنیا میں ہر بار اہم مقام اور راستہ ایک ہی جگہ رہے۔ آرائش کم ہو تو بھی ضروری راستہ، علامت اور کردار نمایاں رہیں۔
- ہر پرزے کی P قطار میں الگ قابل شناخت شکل، بنیادی منظر، ہلکی شکل، گردش، کام، فیکٹری، مواد کا اشارہ، پہیلی، وجہ، دوبارہ کوشش، انوینٹری، ورچوئل مقام، نصب منظر اور محفوظ ID لازم ہیں۔ کسی دوسرے پرزے کا نام بدل کر شمار نہ کریں۔ ہر منظر کے لیے دور اور قریب کی تفصیل، سائے، مختصر حرکت اور کم حرکت والا متبادل اسی سورس میں رکھیں۔
- فوٹو موڈ میں تصویر کی فائل کے بجائے خطہ، وقت، کیمرہ، اداکاروں کی حالت اور منظر کا بیج محفوظ کریں۔ البم کھلنے پر منظر دوبارہ بنے۔ مینو اور نقشہ بھی کوڈ کے خطوط، شکلوں اور ڈیوائس کے دستیاب حروف سے بنیں۔ آواز کے اشارے کوڈ سے پیدا ہوں۔ آف لائن آواز دستیاب نہ ہو تو تمام معلومات متن اور نشان سے ملیں۔
- پوسٹر 01 کا تعلق S017–S020 اور S045 سے، 02 کا S037–S040 اور S046–S060 سے، 03 کا S013–S016 اور S061–S064 سے، 04 کا S021–S036 سے، 05 کا S025–S044 سے ہے۔ S009–S012 سب کے مشترکہ بصری اوزار ہیں۔ تصویری انداز ہدف ہے، عین وہی تصویری معیار ابھی ثابت نہیں۔

### پہلی اسکرین اور زبانیں

پہلی بار پوری اسکرین پر زبانوں کے مقامی نام دکھائیں۔ فون کی زبان صرف تجویز ہو۔ منتخب زبان میں «جاری رکھیں» کا فوری نمونہ دکھائیں۔ انتخاب پروفائل میں محفوظ ہو۔ ہر مینو میں دنیا کے نشان سے زبان دوبارہ بدل سکے۔ تبدیلی پر مشن، بٹوہ اور موجودہ جگہ برقرار رہیں۔ ترجمے مقامی سورس میں ہوں۔ انٹرنیٹ یا مشینی ترجمے کی سروس درکار نہ ہو۔

ہر L قطار کا دائرہ مینو، ڈائری، مکالمے، اشیا، تمام 48 پرزے، اشارے، نقشے، سبق، کنٹرول، غلطی اور کامیابی کے پیغامات ہیں۔ صرف زبان کا نام درج کرنا تکمیل نہیں۔ مقامی نام کے ساتھ انگریزی فنی اصطلاح اختیاری ہے۔ اردو، عربی اور فارسی میں جوڑ، مخلوط اعداد، دائیں سے بائیں ترتیب اور لمبی سطروں کا خیال رکھیں۔ سمت کے تیر اور جغرافیہ نہ پلٹیں۔ فون پر متعلقہ رسم الخط نہ ملے تو واضح متبادل زبان منتخب کروائیں۔ متن غائب ہونے پر انگریزی دکھائیں اور نامکمل قطار کھلی رکھیں۔ 16 زبانیں مجوزہ ابتدائی انتخاب ہیں۔ ہر زبان میں ریکارڈ شدہ ڈبنگ شامل نہیں۔

### کھلاڑی کیا سیکھ کر جائے گا

کھلاڑی پرواز یا آزاد سفر فوراً چن سکتا ہے۔ علم کی ڈائری کسی مشن کی شرط کے بغیر کھلے۔ ہر پرزے کا نام، ایک جملے میں کام، اس کی متحرک مثال، ایک عام غلط فہمی اور روزمرہ سے تعلق دکھائیں۔ سبق کے اختتام پر «کیا دیکھا؟»، «ایسا کیوں ہوا؟» اور «یہ بات کہاں اور کام آئے گی؟» کا انتخاب دیں۔ 

مثال کے طور پر پہیوں کے باب میں ایک ہی کھلونا دو مختلف سطحوں پر حرکت کرتا ہے۔ کھلاڑی فرق دیکھتا ہے، رگڑ کی وضاحت پڑھتا ہے اور پھر دوسری سطح کے بارے میں اندازہ لگاتا ہے۔ بجٹ کے باب میں دو سفر اور ایک مشترکہ ترسیل کا خرچ سامنے رکھتا ہے۔ آخری صفحے پر آٹھ عنوانوں میں «دیکھا»، «مدد سے سمجھا» اور «خود سمجھایا» الگ ہوں۔ صرف پرزہ ملنے سے علم کا درجہ خود نہ بڑھے۔ ہر عنوان سے مختصر مشق اور متعلقہ مقام دوبارہ کھلے۔ ہر اگلی مہم میں یہی ڈائری نئے موضوع کے ساتھ استعمال ہو۔ کوئی لازمی امتحان یا آن لائن درجہ بندی نہیں۔



<a name="world"></a>

## آزاد دنیا • World Pass

**بنیادی فیصلہ** — گیم کھولتے ہی «آزاد سفر» اور «کہانی» برابر نمایاں ہوں۔ پہلے کھیلنے والے کو زبان چننے کے بعد کوئی سبق، مشن، کرایہ یا لاگ اِن پورا کیے بغیر جگہ منتخب کرنے دیں۔ جس کا کھیل محفوظ ہے اسے «وہیں سے جاری رکھیں» بھی دکھائیں۔ پرانے افتتاحی پوسٹر میں مینو کی جگہ اس فیصلے کو ترجیح دیں۔ اس حصے کے اصول پوری دستاویز میں سفر اور کہانی کی شرطوں پر مقدم ہیں۔

![چھ خیالی علاقوں کا سفری نقشہ](Designs/Posters/04-World-Pass.png)

### ایک ہی دنیا میں تین طرح سے کھیلیں

- **آزاد سفر** میں مقام چنیں، پیدل نکلیں، کلب کی سواری لیں یا مفت جہاز سے پرواز کریں۔ پہلا منظر چنتے ہی کنٹرول کھلاڑی کے پاس ہو۔ اسکرین پر کہانی کا تیر، الٹی گنتی اور خود کھلنے والا مشن بند رہیں۔ جہاں چاہیں اپنا نشان رکھیں۔ نشان مٹانے سے کام منسوخ نہ ہو۔
- **کہانی** میں ورکشاپ کی ڈائری کھولیں۔ S01-C سے آگے صرف اسی انتخاب پر جائیں۔ 48 کارڈ، ڈائری، معائنہ اور تین دائرے صرف اپنے تیار کیے ہوئے جہاز کا اختتام پانے کی شرط ہیں۔ کلب کی مفت پرواز کا کوئی آخری دائرہ نہیں۔ کہانی کی دعوت دوبارہ صرف جرنل سے کھلے۔
- **ورکشاپ** ہر علاقے کے کلب سے دستیاب ہے۔ پہلے دن سے نمائشی جہاز کا رنگ، پٹی، دم کا نشان اور کیمرہ چنیں۔ تین تیار نمونوں پر شکل کا فرق دیکھیں۔ اپنی پسند کا ڈیزائن محفوظ کرکے بعد میں اپنے جہاز پر لگائیں۔ نمائشی پرزے کہانی کی گنتی نہیں بڑھاتے۔
- ایان یا زارا کا انتخاب کلب پر بدل سکیں۔ ساتھی کو ساتھ رکھیں یا تنہا گھومیں۔ اشارے دونوں صورتوں میں جرنل سے دستیاب ہوں۔ بالغ رہنما سفر کی کہانی میں موجود رہیں۔ مرکزی کردار بدلنے سے اشیا، گفتگو یا رقم دوبارہ نہ ملے۔

### چھ خطے، بارہ اختیاری سرگرمیاں

یہ دنیا مختلف جغرافیائی ماحول سے متاثر چھ خیالی، مقامی طور پر محفوظ کھلے خطوں پر مشتمل ہے۔ تمام چھ پہلے دن دستیاب ہیں۔ خطوں کے درمیان نقشے سے مختصر قابلِ ترک سفر ہے۔ ہر خطے میں پیدل راستہ، سواری کا چکر، پرواز کا مقام، کلب اور دو سرگرمیاں ہوں۔ عالمی نقشے کی تصویر ماحول کا حوالہ ہے۔ مقامات کی شناخت نیچے دیے گئے نمبروں اور ناموں سے کریں۔

| مقام | بغیر مشن کے کیا کریں | پہلی سرگرمی اور کامیابی | دوسری سرگرمی اور کامیابی | دنیا میں نظر آنے والا اثر |
|---|---|---|---|---|
| W1 قراقرم | صحن سے دیودار کے پل تک سائیکل | پل، چھت اور برفانی چوٹی ایک فریم میں لائیں | تین رنگ کی پتنگوں کو ان کی ڈور کے نشان سے ملائیں | چوک پر پتنگوں کی قطار |
| W2 ساحلی بازار | فیری کی چھت سے بندرگاہ دیکھیں | کشتی پر بنے دو نقش درست گودی سے ملائیں | نقشے کے بغیر گھنٹی، نیلی چھت اور گھڑی والی گلی تلاش کریں | شام کو بازار کے فانوس روشن |
| W3 سبز وادی | کھیتوں کے بیچ ٹرین میں بیٹھیں یا پگڈنڈی پر چلیں | تصویر میں پل کا غائب عکس مکمل کریں | صرف دو اسٹاپ میں پھول اور چائے کی ٹوکری پہنچائیں، دونوں سامان ایک ہی اسٹاپ پر لیں | اسٹیشن پر پھولوں کی نمائش |
| W4 سنہری صحرا | میلے کے کھلے ڈرائیونگ پارک میں بگی چلائیں | دو راستوں میں سے ایک چن کر تین جھنڈے چھوئیں | رصدگاہ میں چار ستاروں کا خاکہ گھما کر ملائیں | رات کو روشن محراب |
| W5 مرجان کی جھیل | شفاف تہہ والی کشتی یا کلب طیارہ لیں | دو چٹانوں کے درمیان قوس کی تصویر لیں | گول، تکونی اور مربّع نشانات والی تین بوئیوں کا اپنا راستہ بنائیں اور پورا کریں | گھاٹ پر کھلاڑی کا روٹ کارڈ |
| W6 شمالی خلیج | برفیلے ساحل پر روشنی کا مینار دیکھیں | آسمانی روشنی کے ساتھ مینار فریم میں رکھیں | برف کے تین ٹکڑوں کے عکس اصل شکلوں سے ملائیں | کلب میں تصویری نمائش |

ہر سرگرمی پہلی بار 50 کریڈٹ اور ایک مقامی اسٹیکر دے۔ دونوں کے بعد متعلقہ منظر تبدیل ہو۔ کل 600 اضافی کریڈٹ، اصل کہانی کے حساب سے الگ رسیدوں میں۔ ایک ہی بٹوے میں دکھائیں۔ ری پلے پر انعام دوبارہ نہیں ملتا۔ کوئی کام قبول نہ کرنے پر بھی تمام راستے، مفت سواری اور وقت بدلنے کا اختیار موجود ہوں۔ W5 اور W6 کی تفریح شروع سے ہے، بعد کی ڈاک اور موسمی مہمات اپنے اضافی قصے لاتی ہیں۔

![آزاد کھیل کے چار منظر](Designs/Posters/05-Free-Roam.png)

### آزاد کھیل کی ایک مثال

زارا ساحلی بازار سے فیری پر بیٹھتی ہے۔ دور نیلی چھت دیکھ کر وہیں نشان لگاتی ہے۔ راستے میں دوست کی ترسیل کی پیشکش آتی ہے۔ «ابھی نہیں» دبانے سے صرف چھوٹا کارڈ ہٹتا ہے۔ وہ صحرا کا بگی ٹریک چنتی ہے، آدھا چکر لگا کر باہر نکلتی ہے اور شمالی خلیج میں شام کا وقت منتخب کرتی ہے۔ مینار کی تصویر مقامی البم میں رہتی ہے۔ اگلی بار اسی مقام پر واپس آ سکتی ہے۔ اس پورے سفر میں کہانی 0/48 پر رہ سکتی ہے۔

### مشن روکنا اور بدلنا

| اختیار | فوری نتیجہ | دوبارہ آنے پر |
|---|---|---|
| صرف دیکھیں | مقصد، متوقع وقت، خرچ، انعام اور متبادل کھلیں | کوئی وعدہ یا کٹوتی نہیں |
| قبول کریں | ایک فعال نشان، باقی کام فہرست میں | اگلا نامکمل قدم دکھائیں |
| بعد میں | نشان اور ٹائمر چھپیں، ادھورا کام محفوظ | پچھلا درست مرحلہ، سامان اور رقم برقرار |
| چھوڑ دیں | عارضی سامان واپس، زیرِ التوا ضمانت واپس، مستقل دریافتیں برقرار | چیلنج نئے سرے سے، مکمل سفر کا کرایہ دوبارہ واپس نہیں |
| آزاد سفر پر جائیں | فعال کام خود رک جائے، واپسی کی جگہ محفوظ ہو | ایک دباؤ سے اسی چیک پوائنٹ پر مفت واپسی |
| راستہ بدلیں | پرانی پیشکش روک کر نئی پیشکش کا خرچ پہلے دکھائیں | ہر رسید اور انعام صرف ایک بار |

تمام A تا H کاؤنٹر شروع سے تعلیمی نمونے پیش کریں۔ کھلاڑی اپنی مرضی سے کوئی بھی اصل کارڈ پہلے حاصل کر سکے، حتیٰ کہ H06 بھی۔ اس کی پہلی کامیابی پر جرنل خاموشی سے بن جائے۔ A01 ہمیشہ مفت ہے۔ پہلے سے مکمل سبق، رسید اور نصب کارڈ کہانی شروع کرنے پر برقرار رہیں۔ 600 کا ابتدائی تحفہ لفافہ کھولنے پر صرف ایک بار ملے۔ اگر A01 پہلے مل گیا ہے تو 01E اور 01F میں موجودہ حالت دکھائیں اور صرف باقی کام کروائیں۔ گروپ کی چھ رسیدیں مکمل ہوتے ہی انعام ملے۔ کہانی کے سراغ الگ فہرست میں رہیں اور ڈائری پڑھتے وقت ان کی داستانی ترتیب بحال ہو۔ آخری ملاقات کے لیے کہانی کا آغاز اور آٹھ مہریں لازم ہیں۔ مکمل آزاد کھیل میں منظر خود نہ چلائیں۔

### دنیا کو زندہ رکھنے والے انتخاب

- صبح، دوپہر، شام اور رات کلب کے نقشے سے منتخب کریں۔ بارش یا صاف موسم بدلنے پر سراغ نہ چھپے۔ دکاندار شام کو اسٹال سے کیفے منتقل ہو تو پرانے اسٹال پر مقام اور خدمات کا بورڈ باقی رہے۔ کوئی حقیقی دن، حاضری، ضائع ہوتا انعام یا نیٹ ورک گھڑی استعمال نہ ہو۔
- پیدل، سائیکل، کشتی، بند تفریحی راستے پر بگی اور آرکیڈ پرواز خود کنٹرول کریں۔ عام سڑک پر بس، ریل اور وین کا سفر بالغ ڈرائیور کے ساتھ ہو۔ سواری چھوڑنے پر قریب ترین محفوظ مقام دکھائیں۔ «راستہ بھول گیا» مفت کلب تک لے جائے۔ سمندر یا خطے کی حد پر اگلی منزل، واپس مڑنے اور وہیں رہنے کے انتخاب ہوں۔
- کلب پر «میرا راستہ» سے تین تا چھ نشان چنیں، نام کی جگہ آئیکن لگائیں، خود آزمائیں۔ اپنی بہترین مقامی کارکردگی سے مقابلہ اختیاری ہو۔ تصویر موڈ میں دنیا رک جائے، انٹرفیس چھپے، زوم اور زاویہ بدلیں۔ 12 مقامی تصویروں کی حد پر اگلی تصویر سے پہلے انتخاب دیں۔ فون کے کیمرے، عوامی شیئرنگ یا رابطوں تک رسائی درکار نہیں۔
- ایک ہاتھ کے لیے مقام دبانے سے چلنا، پرواز کے لیے خودکار توازن اور اختیاری سمت کا تیر۔ خاموش کھیل میں گھنٹی کی جگہ لہروں کا نشان ہو۔ رنگ کے ساتھ ہر پتنگ پر الگ شکل ہو۔ فوٹو چیلنج میں واضح فریم اور خودکار سیدھ دستیاب ہوں۔ اسکرین پر ایک وقت میں صرف قریب کا فعل نمایاں ہو۔

### فنی حدود اور محفوظ حالت

چھوٹے فون پر ایک ہی فعال خطہ، باقی دنیا کے لیے نقشہ۔ پرانے 65 MB علاقائی بجٹ میں 23 مشترکہ، 12 قراقرم، 10 ساحل اور باقی چار کے لیے 5 فی خطہ تجویز ہیں۔ مختلف علاقوں کے لیے مشترکہ عمارتیں، الگ چھتیں، نباتات اور رنگ۔ سجاوٹ کم کرتے وقت کسی سرگرمی کا نشان نہ ہٹے۔ اگر ہدف پورا نہ ہو تو پہلے اصل فون کے نتائج کے ساتھ منصوبہ دوبارہ دیکھیں۔ لازمی مواد کو خاموشی سے آن لائن نہ منتقل کریں۔

ہر مقامی پروفائل میں مقام، سواری، منتخب وقت، نشان، پسندیدہ راستے، سرگرمی کی رسیدیں، فعال اور رکے کام، کہانی کی علیحدہ حالت اور البم محفوظ کریں۔ پرانے سیو پر نئے چھ علاقے کھولیں، پہلے کے 48 نمبروں اور بٹوے کو نہ چھیڑیں۔

### پلے اسٹور سے حاصل کردہ ڈیزائن فیصلے

جائزہ ڈویلپر کی شائع کردہ تفصیل پر مبنی ہے۔ ان گیمز کے عملی کارکردگی ٹیسٹ نہیں کیے گئے۔

| گیم | فہرست میں نمایاں تجربہ | SKYCRAFT میں الگ اطلاق |
|---|---|---|
| [SimplePlanes](https://play.google.com/store/apps/details?id=com.jundroo.SimplePlanes) | پرزوں سے ڈیزائن اور تجرباتی پرواز | کلب کے نمونے پر پہلے رنگ آزمائیں، حاصل کردہ حصوں سے بنے جہاز پر اپنی شناخت رکھیں |
| [OTR](https://play.google.com/store/apps/details?id=com.dogbytegames.offtheroad) | مختلف سواریاں، کھوج اور سامان کی ترسیل | سواری بدلتے وقت تعلیمی سفر، ادھورے کام اور سامان برقرار |
| [Flight Pilot](https://play.google.com/store/apps/details?id=com.fungames.flightpilot) | کھلے نقشے میں آزاد پرواز | پہلے ہی دن بلا شرط کلب پرواز، اپنا راستہ، بعد میں اپنے جہاز کی تقریب |

اصل شناخت قراقرم کے بچے، گم شدہ صفحہ، علمی ورکشاپ اور بدلتی دنیا ہیں۔ نقشے، نام، کردار، آواز اور انٹرفیس اصل رہیں۔ پلے اسٹور پر آزاد سفر کی اصل ریکارڈنگ پہلے دکھائیں اور اس کے بعد اختیاری کہانی۔ حتمی تشہیر میں وہی خصوصیات دکھائیں جو ریلیز میں آزمائی گئی ہوں۔

## 1. Mission and non-negotiable product vision

- SKYCRAFT is an original, family-friendly, educational third-person 3D open-world adventure. The player investigates clues, travels between regions, talks to mentors and suppliers, solves fair logical challenges, gathers materials, completes fictional factory missions, assembles a virtual civilian aircraft and completes the first flight.
- تمام کردار مکمل طور پر منفرد، humanized 3D کارٹون، دلکش اور اعلیٰ معیار کے ہوں گے۔ بنیادی کہانی میں زیادہ تر بچے اور ان کے دوست ہوں گے؛ بالغ استاد، انجینئر اور دیگر ذمہ دار ماہرین ان کی رہنمائی کریں گے۔ فوٹو ریئلسٹک حقیقی افراد اور پہلے سے موجود مشہور کرداروں کی نقل استعمال نہیں ہوگی۔
- Premium stylized art, natural anatomy and expressive animation, beautiful environments, readable amber/charcoal interface, strong narrative, meaningful exploration, and intelligent challenges must remain recognizable on every supported graphics tier.
- Preserve all core missions, educational explanations, inventory, interactive conversations, puzzle accessibility, save progress and flight gameplay across profiles. Only the visual detail, render workload, nonessential background activity and asset residency may scale. No player must lose mission progress because of a graphics change.
- Aircraft components are represented through simplified virtual educational models, names, purposes and fictional game assembly interactions. This is entertainment, not a certified aircraft manufacturing or flight-training guide.
- One maintainable Android-first product and one gameplay/save-data model. Avoid maintaining separate gameplay implementations or forks for low-end and high-end phones.

### 1A. Fully offline and child-led story rules (owner direction)

- **مکمل آف لائن گیم:** انٹرنیٹ صرف ابتدائی Google Play installation یا صارف کی مرضی کی مفت اپ ڈیٹس کے لیے ہوسکتا ہے۔ ایک بار مکمل گیم انسٹال ہو تو airplane mode، بغیر SIM، بغیر Wi-Fi اور بغیر اکاؤنٹ کے بھی نئی گیم شروع، تمام جاری شدہ کہانی اور مشنز مکمل، مقامی save/continue، تمام لازمی نقشے، تعلیمی کارڈ، آڈیو، مشن اشارے اور کنٹرول دستیاب رہیں۔ No first-launch download, remote configuration, online entitlement, advertisements, server claims, mandatory patch check, AI API, or network-dependent puzzles.
- Optional free online content or app updates can be opened only on user request, preferably through a parent-facing section for children. Updates are secondary to play, clearly state download size, fail gracefully offline, and do not lock existing missions, remove saves, collect unnecessary personal data, or make the story artificially depend on connectivity.
- Use child-led adventure storytelling, friendship, intelligence, humor, curiosity, mild mystery, suspense and varied atmosphere. Fictional disappearance/theft of non-dangerous clues and investigation can add gentle mystery; no glamorization or instruction in wrongdoing, realistic weapon use, graphic injury, extreme horror, threatening jump scares or cruelty. Children investigate with responsible adult guidance, safe virtual activities and appropriate help. Emotional stakes come from discovery and problem-solving.
- Every chapter teaches a general aviation or material-science concept (aircraft part identification, purpose, material properties, simplified virtual factory stages, quality reasoning, safety awareness and planning). Explain concepts in approachable language and use progressively challenging puzzles with optional hints and feedback. Fictional production simulations are educational abstractions, not actionable real-aircraft construction instructions. Do not use a real engineering blueprint or claim that an in-game build is safe or flight-certified.
- Keep scenes varied: scenic travel, discoveries, dialogue, logic, optional observation challenges, gentle suspense, workshops, animated lessons and rewarding achievements. Do not repeatedly ask the player to collect glowing objects in empty spaces. Avoid time-pressure barriers preventing children from learning; adjust hint level, optional complexity and resource-management challenge, while all difficulty modes retain the complete educational story.
- All six regions, education cards, menus and saves work offline by design.

## 2. Android compatibility objective and actual limits

**Primary ambition:** support compatible Android devices with physical RAM starting from 1 GB; scale upward through 2, 3, 4, 6, 8, 12, 16 GB and future devices without arbitrarily excluding higher capacities.

**Important:** RAM alone does not prove compatibility. The minimum for running an engine is not a promise that a large 3D game runs smoothly. Available process memory, GPU and driver support, CPU architecture, OS version, storage throughput, thermal headroom, screen resolution and battery state all matter. Android shares physical memory between processes and GPU resources. The game must never advertise universal support or guaranteed frame rates before physical-device testing.

Use the Unity C# and URP source baseline described below. Engine version, hardware compatibility and release requirements remain unconfirmed. No tooling runs in this phase.
## 3. Languages, engines and technology stack

| Area | Planned technology | Scope |
|---|---|---|
| Core game | C# in a supported Unity 6 LTS | Gameplay, interactions, quests, inventory, world management, save system, input and quality controller. |
| Runtime rendering | Universal Render Pipeline (URP) plus ShaderLab/HLSL where necessary | One scalable mobile 3D renderer. Use simple validated shader variants; no HDRP dependency. |
| Android compatibility | ARM64 IL2CPP; ARMv7 IL2CPP where supported by selected toolchain/device coverage | 64-bit Play support is mandatory; consider 32-bit for compatible legacy devices only after testing. |
| Android native bridge | Kotlin or Java only where a required platform function is not covered by Unity | Narrow, optional and version-guarded interfaces. No second gameplay framework. |
| Native performance | C/C++ only for a verified, necessary native plugin or profiled bottleneck | Prefer Unity's managed architecture and measured optimization. IL2CPP generates native code as part of the build. |
| Visuals | Procedural geometry, code-defined rigs and shaders | Source only, including maps and interface artwork |
| Data | Source-defined catalogs and versioned local saves | Ship no separate asset datasets |
| Interface | C# generated layouts and system text | Scalable multilingual landscape controls |
| Mobile input | Unity Input System | Touch controls and optional accessible alternatives. |
| Sound | Procedural cues and environmental synthesis | Bounded voices, captions and offline device speech when available |

Flutter/Dart is not part of the 3D runtime. Do not introduce additional frameworks solely because they are modern. Apply Jobs/Burst, GPU instancing and other advanced packages only if supported and profiling verifies a useful performance gain; preserve fallback paths.

## 4. Automatic device capability and adaptive rendering system

Design a device capability and quality controller as a first-class system. It must not classify using only the phone brand, CPU name, core count or RAM number.

1. **First launch:** read supported graphics APIs/features, approximate total RAM and low-memory classification, ABI, Android version, display size/refresh rate, available storage and GPU capabilities. Use a conservative default; keep the initial UI/boot scene lightweight. Use normal gameplay feedback only.
2. **Choose a tier:** use the weakest critical resource and validated device behavior. A phone with 8 GB RAM but a weak GPU can select a lower tier. Use a tested Vulkan path on modern devices and GLES fallback when supported by that engine and device. Validate manifests and distribution filters; do not assume a renderer fallback can bypass an unsupported API.
3. **Runtime feedback:** monitor rolling CPU and GPU frame times, frame pacing, memory pressure, GC/allocation spikes, temperature/thermal state where supported, and asset loading. Use Unity Adaptive Performance/Android ADPF when a compatible provider/API is available; otherwise use measured frame-time and memory-based fallbacks. The deprecated Android Memory Advice beta must not be a dependency.
4. **Automatic scaling:** reduce settings in a controlled order based on whether the bottleneck is GPU, CPU or memory. Gradual adjustments, hysteresis, settling time and a cooldown prevent rapid quality oscillation and repeated asset loading.
5. **GPU-bound:** reduce internal render resolution, visual effects, shadow distance/quality, reflections, anti-aliasing and decorative mesh/vegetation density. Keep text, touch controls and puzzle elements at readable UI resolution.
6. **CPU-bound:** reduce nonessential crowd activity, distant AI/animation frequency, decorative simulation and culling overhead. Preserve input response, collision, core mission logic and flight/gameplay behavior. Do not arbitrarily change gameplay physics or puzzle difficulty with FPS.
7. **Memory-bound:** evict optional assets, LODs, textures, unused audio and caches; limit asynchronous loading concurrency. On Unity low-memory notifications, use a safe recovery path, save progress, downgrade residency and avoid reloading evicted content immediately. Never inflate heap or force resources beyond safe platform capabilities.
8. **Thermal or battery stress:** lower workload and sustainable target frame rate, honor OS power/game-mode signals where available, and provide a battery-saver option. Never overclock the device or require root access or modified operating systems.
9. **Recovery:** raise quality slowly after sustained headroom. Avoid expensive profile switches and shader compilation during critical gameplay; defer asset swaps to safe opportunities.
10. **Player control:** Auto (default), Battery Saver, Ultra Low/Lite, Low, Balanced, High and Ultra (when validated). Players can cap their preferred quality and FPS. Safety downgrades for overheating or severe memory pressure may override a manual preference, with clear nonintrusive status feedback. Remember preferences locally and allow reset/recalibration.
11. **Privacy:** classify devices locally without collecting persistent device fingerprints; no mandatory analytics, unnecessary permissions or network access for basic gameplay.

## 5. Graphics profiles and initial engineering budgets

RAM bands below are approximate eligibility hints only; measured capability selects final quality. These figures are **provisional design budgets, not benchmark results or device guarantees**. no release claim based solely on these numbers. Internal resolution scale is relative to the configured render surface; UI remains legible at the device's native UI scale.

| Profile | Nominal device | FPS target | Initial internal scale | Art and rendering policy |
|---|---|---|---|---|
| Ultra Low / Lite | 1 GB RAM, compatible weak CPU/GPU | 30 proposed; emergency lower cap only as a temporary recovery | 0.50–0.65 | Minimal forward URP, very small streamed sectors, procedural lighting, procedural surface colors, few background NPCs, no costly post-effects, simple contact/blob shadows if affordable. |
| Low | 2–3 GB | 30 | 0.65–0.75 | Lightweight textures and mesh LODs, short shadow distance or procedural shadows, modest vegetation and particles. |
| Balanced | 4–5 GB | 30; 45 only on suitable tested refresh rate | 0.75–0.90 | Medium LODs, controlled real-time shadows and effects, moderate background density. |
| High | 6–8 GB | 30/60 selectable where sustained | 0.90–1.00 | Richer textures, improved lighting, detailed landscapes, more background life and shadows. |
| Ultra | 12 GB+ and proven fast GPU/CPU, or other validated high-capability hardware | 60 target; higher refresh optional only if validated | Up to 1.00 | Highest validated art assets and effects, greater view distance, quality shadows and weather; never assume RAM alone qualifies. |


Use a self-contained offline source design. Generate detail on demand and release inactive geometry.

Frame-time budgets: 30 FPS ≈ 33.3 ms; 45 FPS ≈ 22.2 ms; 60 FPS ≈ 16.7 ms. Target consistent presentation using Android optimized frame pacing and refresh-rate-compatible caps. Report measured sustained rates and slow frames instead of assuming peak FPS is representative.

## 5A. Compact game size and low-memory mandate (owner priority)

**صارف کی بنیادی ترجیح:** SKYCRAFT کو کم RAM، کم ڈاؤن لوڈ MBs اور کم اسٹوریج کے اندر ممکنہ حد تک خوب صورت، مکمل اور دلچسپ بنانا ہے۔ یہ ترجیح تمام آئندہ ڈیزائنوں، اثاثوں، سینز، فنکشنز اور ڈیولپمنٹ کے فیصلوں پر لاگو ہوگی۔ صرف پہلے ڈاؤن لوڈ کو چھوٹا دکھانا کافی نہیں؛ مکمل لازمی پہلے لیول کا ڈاؤن لوڈ اور حقیقی installed footprint بھی کم رکھنا ہوگا۔

### Proposed measurable size budgets — not tested or guaranteed

| Measurement | Provisional target / priority |
|---|---|
| Initial compressed device-specific download | 80–120 MB; stretch target 100 MB or less |
| Full mandatory Level 01 Lite content, including the initial download | At most 250 MB total compressed download if feasible |
| Full Level 01 Lite installed footprint | Aim for 500 MB or less after installation, excluding separately elected HD packs; measure actual disk space, updates and temporary space |
| 1 GB devices, active gameplay memory | Aim for 200–250 MiB PSS steady-state; initial short peak target at or below 300 MiB, subject to actual device-safe measurements and native/GPU metrics |

These are strict planning ambitions to test, optimize and revise transparently, not evidence that the complete game currently fits the budgets. Report initial store download, total required download for Level 01, installed footprint, optional packs, cache/save data and temporary install/update requirements separately. Never market a small base app as the complete game if additional mandatory downloads are required. Preserve the core Level 01 gameplay on every validated profile; no hidden mandatory high-resolution downloads.

### Footprint optimization requirements

1. Generate a lightweight baseline and vary geometry density, material complexity and movement by profile.
2. Every asset must justify its installed size, runtime memory cost and visual benefit. Use small validated meshes and LODs, appropriate texture sizes and GPU-native compression, optimized skeletal animation data and compressed audio. Do not package large source Blender files, poster images, reference art, duplicate unused models, editor-only files or redundant textures into the game runtime.
3. Establish a size and memory budget before approving each scene and asset category. During actual development, inspect Unity build reports, device-specific AAB download estimates and real installed packages to identify oversized content and dependency bloat. Keep only required packages and supported native dependencies; strip unused code and shader variants safely. Retain 64-bit compatibility and validated low-end fallback.
4. Separate compressed downloads from in-use RAM. Loading a compact file can require considerably more memory after decompression. Use small, asynchronously loaded sectors; limit concurrent decoding/loading, release unused assets predictably and avoid simultaneous high-memory copies. Never load every region, factory, vehicle, voice clip or aircraft at boot.
5. Deliver one compact complete core game. All mandatory regions, story content, models, puzzles, audio, localized interface and lessons for the currently released game must be delivered with the app installation (install-time asset packs if needed). Base Lite art is sufficient for all mandatory gameplay. High-detail graphics, future expansions and optional voice enhancements may be offered as free, clearly sized, user-initiated downloads; offer Wi-Fi-only controls, pause/resume and storage checks. No required download, sign-in, advertising or internet check after installation to begin or finish any released core story mission.
6. Keep optional caches bounded and reclaimable, preserve saves and purchased/unlocked content metadata, provide clear safe controls to remove optional downloaded packs, and recover cleanly from storage exhaustion or interrupted downloads. Never delete user progress to reclaim space.
7. Treat app startup, world transitions, repeated travel, factory scenes, flight and returning from the background as peak-memory scenarios. Log and profile these locally on representative 1 GB and 2 GB devices, plus higher profiles. A smaller download must not introduce frequent stutter, memory pressure, crashes or unnecessarily long loads.
8. If actual complete Level 01 cannot meet the proposed budget, first optimize scene scope, duplication, asset density, compression, package dependencies and streaming. Present the real measured footprint, trade-offs and revised options to the owner before enlarging mandatory content or changing device support. Do not compromise essential puzzles, accessibility, offline functionality or save integrity merely to reach a marketing number.

**Design approval gate:** each new poster/scene specification must describe what the Lite profile retains, what decorative detail scales down or becomes optional, which assets can be reused, and any expected memory/download risk. No coding or build is authorized during the present design phase.

## 6. World streaming and asset architecture

- Partition the world into connected regions and smaller content sectors to preserve the feeling of a vast open world without loading countries, factories or terrain simultaneously. Use lightweight map representation for long-distance travel. Design streaming boundaries, safe transitions, prefetch zones and recovery if a load fails.
- Use Unity Addressables/additive asynchronous loading where appropriate; independently load/unload terrain cells, NPC groups, workshop interiors, aircraft models, localization and audio. Limit concurrent operations according to profile; avoid synchronous loading and loading spikes.
- Use model LOD groups, collision proxies, occlusion/frustum/distance culling, terrain LODs, instancing/batching, atlases and modular reuse. Profile SRP Batcher, GPU instancing and other optimizations; choose compatible strategies, don't assume every combination improves performance.
- Original art assets must be designed with mobile triangle, material, draw-call, animation, texture and memory budgets. Create explicit Lite/Low/High variants; keep recognizable silhouette and color. Use mipmaps and GPU-native compression; ETC2 fallback on compatible GLES devices and ASTC where supported, with Play texture-compression targeting as validated. Avoid runtime decompression of unsupported formats.
- Compute simplified lighting and shading procedurally.
- Bound synthesized voices and reuse audio buffers.
- Keep core world state separate from rendering and persistent across unload/reload. Only nearby entities need detailed animation/AI; distant entities maintain simple simulation states. Puzzle clues and important interactables must stay readable and accessible on all profiles.

## 7. Software architecture and content rules (for future implementation)

Design modular systems with clear boundaries: game bootstrap; capability/quality controller; world streaming; character and camera/input; NPC dialogue; quest and puzzle engine; resource/inventory/economy; fictional factory challenges; virtual assembly/inspection; flight simulation; art/audio presentation; save/load; localization; and Android build integration.

- Use data-driven mission definitions with unique IDs, prerequisites, success/failure states, hints, accessible feedback, rewards and recovery. No soft locks; player can retry or use an alternate solution when the story allows.
- Do not tie simulation correctness to render frame rate. Maintain stable game time and carefully profiled fixed-step physics. Keep input responsive even while quality or assets change.
- Fully offline core play after the initial complete app installation. Make every released main-story mission, region, lesson, save and control available without a network, account, ads or server dependency. Save at meaningful events, use versioned transactional saves with safe recovery, handle app pause/resume, interruptions, rotation constraints, low storage and process restarts. Preserve progress when the OS kills a background process.
- No code unrelated to the approved milestone, no broken placeholders presented as features, no secret API keys or signing material in this public repository. Use original or appropriately licensed assets and record provenance. Pin dependencies, prefer supported packages, avoid unreviewed SDKs and collect only necessary data with consent if such features are approved later.
- Family-friendly content and accessibility: non-punitive hint system, readable contrast, comfortable touch targets, adjustable text/volume and camera sensitivity; localize Urdu/English layout and test right-to-left text. Preserve clear challenge feedback and rewarding progress.
- High quality means a coherent world, reliable gameplay, visual consistency and measured stable performance. Do not prioritize decorative graphics at the expense of usability, memory safety or core gameplay.

## 8–10. Repository scope

[Source-only work order](#coding) governs future implementation. Build, testing and distribution are excluded.
## 11. Research references (official sources)

The following references support platform facts and recommended approaches. The graphics settings, budgets, milestones and gameplay design above are project-specific proposals, not measured performance or official requirements unless marked as such.

1. [Unity 6.3 LTS player requirements](https://docs.unity.com/en-us/engine/6000.3/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements) — Android/API/ABI, RAM and graphics requirements.
2. [Unity 6.3 Android compatibility](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/introducing/requirements-and-compatibility) — GLES 3.0 support and API 36 targeting.
3. [Unity 6.7 LTS player requirements](https://docs.unity.com/en-us/engine/6000.7/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements) — Android/API/ABI, RAM and graphics requirements.
4. [Unity 6.7 Android compatibility](https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/android/introducing/requirements-and-compatibility) — GLES 3.1 minimum, Vulkan and URP.
5. [Unity Adaptive Performance](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/runtime-performance-scaling/adaptive-performance/introduction) — workload adaptation and bottleneck/thermal signals.
6. [Android Dynamic Performance Framework](https://developer.android.com/games/optimize/adpf) — Android thermal/CPU optimization.
7. [Android game memory management](https://developer.android.com/games/optimize/memory-overview) — process memory management and measurement.
8. [Unity rendering optimization on mobile](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/mobile-performance-optimization/mobile-optimize-rendering) — mobile rendering and bandwidth.
9. [Unity mobile memory reduction](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/mobile-performance-optimization/mobile-reduce-memory) — memory risks and asset management.
10. [Unity Addressables asynchronous scenes](https://docs.unity.com/en-us/com.unity.addressables/4.1.2/manual/loading-scenes) — asynchronous loading; select package version compatible with chosen engine.
11. [Android frame pacing and slow-session guidance](https://developer.android.com/games/optimize/vitals/slow-session) — frame pacing and sustained performance.
12. [Play texture compression targeting](https://developer.android.com/guide/playcore/asset-delivery/texture-compression) — device-specific texture delivery.
13. [Android 16 KB page size compatibility](https://developer.android.com/guide/practices/page-sizes) — native library and build compatibility.
14. [Google Play target API requirements](https://support.google.com/googleplay/android-developer/answer/11926878) — current API target levels; verify again before release.
15. [Play Console technical quality requirements](https://support.google.com/googleplay/android-developer/answer/17492799) — 64-bit and 16 KB compatibility.
16. [Unity mobile settings reference](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/mobile-performance-optimization/mobile-settings-reference) — mobile build and rendering considerations.

**Master command status:** Design specification only. No game source code, Unity project, build or implementation has been created by this document.


# Design 01 — The Beginning / Scene 01: The Missing Page

**Status:** Visual concept and design specification; no code, audio, animation, gameplay, UI implementation or builds have been made.  
**Revision:** Child-led original humanized 3D cartoon visual direction, replacing the earlier provisional adult lead.  
**Scene ID:** L01-S01 · First launch through first playable tutorial.  
**Scope:** Design 01 of 18; story, boot, main menu, difficulty selection, narrated opening and first objective.

## Visual concept poster (the exact image shared in chat for review)

![SKYCRAFT Scene 01 — The Missing Page; six visual mockups of launch, live menu, difficulty, arrival, mystery and first gameplay](Designs/Posters/01-The-Missing-Page.png)

This is the original generated concept poster, not an actual screenshot or final production art. The reference is for design/production review and is not an asset to bundle into the game runtime. Exact original PNG SHA-256: 58e82c2dde1ae833f534dca4a6850238fe6c7ba5505669f9393396e27bb8bec9. In screen 06, the mountain/wind/sun cards are provisional atmospheric journal clue icons visible before interaction; after inspecting the journal, the actual educational matching UI displays the aircraft-part icons described below. All characters and environments must be created as original rigged 3D assets; use the composition, colors and understandable screen hierarchy as reference. Proposed names/dialogue and screen positions remain editable in subsequent design review.

## A. Characters, atmosphere and opening premise

- **Ayaan / ایان** (proposed age 12): curious and observant child inventor; dark tousled hair, warm aviator-style jacket and contrasting backpack; default playable character for this chapter.
- **Zara / زارا** (proposed age 12): courageous, resourceful child friend; teal jacket and satchel; contributes clues and questions. She is an important peer, not merely a decorative companion.
- **Ustad Rahim / استاد رحیم:** kind adult mentor and retired workshop engineer; silver beard, traditional cap, warm clothing; encourages thinking, makes virtual safety boundaries clear and assists the children.
- Setting: a fictional Karakoram mountain village, an old workshop surrounded by green hills and snow-covered peaks; striking golden daylight gradually changing to soft rain and cool shadows inside. Maintain beautiful original 3D cartoon styling and humanized expressive faces, accurate hands and proportions. No real faces or copied characters.
- Mystery: the old inventor's journal is missing a page. A harmless clue hints at a trail of materials, puzzles and places. The children investigate with the mentor; nobody is threatened or injured. Curious suspense, not distressing horror. This question drives future chapters: what was recorded on the missing page, and who moved it?

## B. Complete screen and scene sequence

| Screen | State and visual | What the player does / what happens next |
|---|---|---|
| S01-A — boot / animated splash | Brief locally loaded skyline and paper glider silhouette crossing SKYCRAFT title; simple camera pan, soft wind and glider whoosh. No ads, online login, loading advertisement or required update. | Launch game. Use real local load status if needed; never fake progress. Let a tap skip optional animation as soon as menu is ready. For Lite/reduced-motion, show lightweight static logo/art and simple fade. |
| S01-B — living main menu | Cozy mountain workshop exterior. Ayaan casually walks/looks toward the hangar, Zara waves nearby, subtle foliage/cloud motion and golden light. Camera gently drifts; all controls stay stationary and readable. Menu animation loops without requiring a video file or streamed assets. | Free Roam and Story share equal priority. Free Roam goes straight to the world selector. Story goes to S01-C; Continue becomes available only with a valid local save; Settings opens language, audio, brightness/motion, accessibility and graphics choices; Optional Updates is secondary and never required. Back from settings returns to same menu. |
| S01-C — choose adventure | Ayaan and Zara portraits, three readable cards: Explorer (more help), Engineer (recommended balanced), Expert (harder optional logic/less help), Begin Journey. Small back button. | Select difficulty and begin. All story areas and learning remain accessible in every mode. Allow changing hint preferences later without deleting progress. Use explicit confirmation before overwriting an existing save; first-time player needs no account. |
| S01-D — arrival / opening cinematic | Wide valley at sunrise, children follow a calm path toward Karakoram workshop, meet Ustad Rahim by door. Gentle camera transitions based on live local 3D or lightweight static panels at low profile, subtitled dialogue. | Watch or skip the short local cinematic. Skipping immediately surfaces the same objective/history in the local journal. No action punishment or time pressure. |
| S01-E — mystery / missing page reveal | Soft rain outside, safe warm workshop interior. Old inventor journal on wooden desk, a page missing. Small flickering lamp, distant creak and music-free atmospheric rain; no jump scare. Zara points at familiar aviation symbols and mentor calmly encourages investigation. | Observe the clue; select Continue / advance subtitle. The missing-page premise and journal objective must be stored in the save, regardless of cinematic playback. |
| S01-F — first playable tutorial | Third-person camera behind Ayaan in a small streamed workshop cell; Zara nearby. Journal highlighted naturally by desk lamp, minimal touch HUD (move stick, camera swipe and interact button, objective text and optional hint). | Move to the workbench, interact with journal, inspect symbols, solve first educational matching challenge. Save completion and unlock the workshop investigation objective for the next scene. |

### Proposed timing and pacing

Boot and transition animation may be about 2–5 seconds on a ready device, but actual startup must be measured, no forced minimum wait. Display menu promptly after local assets are available. Main menu has no forced cinematic. Arrival cinematic about 25–35 seconds and journal reveal about 15–25 seconds, with skip/advance and subtitles; first playable tutorial about 2–4 minutes depending on player. All timings are design targets and can be adjusted as a provisional design estimate.

## C. Narrative script (proposed Urdu dialogue with English UI equivalents)

**Opening visuals:** Paper glider, mountain panorama, village pathway, warm-colored workshop. The mentor opens the door to greet the children.

**استاد رحیم:** ہر بڑی ایجاد ایک سوال سے شروع ہوتی ہے۔ تم دونوں کو ایک ایسی اڑان کا خواب پورا کرنا ہے جس کی کہانی ابھی ادھوری ہے۔  
**ایان:** لیکن استاد جی، ہم شروع کہاں سے کریں؟  
**زارا:** دیکھو، یہاں تو ایک پرانی نوٹ بک بھی ہے!  
**استاد رحیم:** یہ میرے استاد کی یادگار ہے۔ اس میں جہاز کے مختلف حصوں کے بارے میں سیکھنے کی بہت سی باتیں لکھی ہیں۔  
**زارا:** رکیے! اس کا ایک صفحہ غائب ہے۔  
**ایان:** شاید باقی صفحات میں کوئی اشارہ ہو۔ ہم اسے کیسے تلاش کریں؟  
**استاد رحیم:** گھبرانے کی ضرورت نہیں۔ پہلے جو معلومات ہمارے پاس ہیں انہیں سمجھو۔ مل کر سوچو، اور جلد بازی نہ کرو۔  
**Objective shown:** Inspect the journal / نوٹ بک کا جائزہ لیں۔

Voice, music and final audio are later production work. Design for optional captions and subtitles in Urdu and English; use brief ambient effects such as paper flutter, wind, birds, soft rain and gentle workshop creaks, with an accessible volume control. Do not make essential hints audio-only.

## D. First cognitive challenge — The Three Symbols

The journal shows three educational icons. **Wing / پر**، **Propeller / پروپیلر** اور **Landing Gear / لینڈنگ گیئر**.
- The abstract clue asks: Which part helps generate lift as air flows around it? Player selects the wing icon, with a short animation explaining the general purpose of a wing.
- Follow-up challenge: match the other two icons to their primary roles (propeller moves air to provide thrust; landing gear supports ground movement and landing). Offer child-friendly visual cards and short explanations.
- Incorrect response provides calm, specific conceptual feedback and allows unlimited retries; Explorer includes a visual hint, Engineer uses a textual clue, Expert may reveal the explanation after a thoughtful attempt. No coins, penalties, lost time, or involuntary ads.
- Correct matching awards a journal entry (not a real aircraft build instruction) and reveals a new harmless clue for the next scene. The next scene opens with a clear instruction such as "Talk to Ustad Rahim"; its detailed mission is deliberately left for the following design.
- The tutorial verifies that movement, camera interaction, captions, controls and first save work. Keep the first task simple enough to learn, then increase multi-step logic later.

## E. Offline, mobile performance and accessibility checklist for Scene 01

- All six states and their required assets are bundled at install time, including offline Urdu/English text, icons, required audio/subtitles and save metadata. No initial content downloads, remote config, login, ad or network wait. Settings/Optional Updates available independent of the opening sequence. If offline, show a brief dismissible message only when the player voluntarily requests updates; gameplay continues.
- Keep boot/title/menu asset count small. Main menu reuses character rigs and a compact workshop exterior rather than loading the world. On 1 GB Lite profile, use a static background or minimal animated loop, procedural light, low-poly LODs and a lightweight fade; preserve exactly the same menu, story and puzzle. High profile may add foliage/motion, lighting and particles. Avoid high-resolution pre-rendered intro videos and duplicate assets.
- Loading: initialize conservative device profile, preload only necessary local assets, avoid large memory spikes. Main gameplay workshop cell loaded asynchronously and never waits for internet. Unload cinematic-only assets on entry. Keep touch controls readable and responsive. Reduced motion, text readability, subtitles, larger buttons and clear skip navigation.
- Save checkpoints: after difficulty/intro start, after the journal discovery, and after first puzzle completion. Restore accurately after pause, process kill, app close and airplane-mode relaunch. Invalid/missing save disables Continue; handle recovery gracefully.
- Asset scope: Ayaan, Zara, Rahim, character rig/animations (walk, wave, point, inspect, talk), modular workshop exterior/interior, small mountain vista, paper glider prop, journal/pages and three educational icons; amber/charcoal UI widgets and localized text. Optional cosmetic details never hide clues or affect success.
- Quality acceptance for future implementation: verify airplane-mode first launch, complete story skip/replay, difficulty choices, fresh start/continue, puzzle wrong/correct/hint paths, update-offline dismissal, touch controls and safe local save. On an actual compatible 1 GB device measure cold/warm startup, active memory, peak transition memory, sustained frame times and input responsiveness. Mark no target complete until tested; no marketing screenshots presented as gameplay until built.
- Scene completion criteria during today's design-only phase: six screen concepts, story and dialogue, first puzzle, complete flow, offline policy, scalable visual direction and the exact visual poster stored and linked here. No source code or implementation.

**End state:** first tutorial completed; the player knows basic touch movement and has learned the three aircraft-part functions, and the missing journal page remains the overarching mystery. Continue the next numbered scene only after review.




# Level 01 — The Aircraft Quest: Research-backed parts, open-world journeys and mission economy

**Status:** DESIGN ONLY, broad system blueprint; no code, assets for production, playable level, aircraft build or completed gameplay.  
**Scope:** The next master-plan expansion after Scene 01 (The Missing Page). It establishes the collection list and mission architecture across Designs 03, 05–14; each detailed scene and poster is still to be planned in order.  
**Aircraft concept:** fictional original civilian strut-equipped high-wing single-piston-engine propeller training aircraft with fixed tricycle landing gear. The game's full-size 3D representation should look structurally credible with recognizable exterior parts, but its fit slots, dependencies, dimensions and mechanics are fictional and not an actual aircraft engineering blueprint.

## A. Research basis — real parts versus game modules

FAA's introductory aeronautical material describes common major structures including fuselage, wings, empennage, landing gear and powerplant. Its overview of aircraft systems further covers engines/propellers, fuel, electrical, ignition, cooling, lubrication and environmental systems. NASA's educational materials explain wing lift, stabilizers, ailerons, rudder, elevator, propulsion and other recognizable parts. Individual part counts are model/configuration dependent; counting fasteners and internal pieces leads to large catalogs. No authoritative fixed number applies to all airplanes, and we have not obtained or reproduced a manufacturer's parts catalog. The 48 below are **48 proposed collectible game modules**, not a real complete bill of materials. One module can represent a paired component or a collection of internal parts; all are presented at conceptual teaching level.

The real-world sources support names and functions. Locations, mission tasks, crafting tokens, economy figures, slots and rewards are invented for SKYCRAFT. Real aircraft production and airworthiness require qualified engineers/technicians, model-specific approved data and appropriate regulatory inspection; the game does not supply dimensions, specifications, actual fabrication instructions, operating procedures or certification. Children never perform dangerous machinery, fuel-handling, electrical or flight operations in real life; all such play is abstract virtual learning under story mentor guidance.

## B. Visual concept board

![SKYCRAFT Level 01 — The Aircraft Quest, eight mobile concept screens](Designs/Posters/02-The-Aircraft-Quest.png)

This new original generated concept board is the exact image shared in chat. Eight screens: parts journal, route/budget planner, earning credits, authorized bank-themed vault logic contest, travel and transport, supervised factory visit, cargo/inventory and virtual assembly. The image is a design reference, not actual gameplay and must not be packaged into the mobile runtime.

Exact original PNG fingerprint (SHA-256): `fa26b105875e9e2a1f5922303ff29e47d14a76d6e52fa580e6675f67b08cee26`.

## C. Complete Level 01 collectible module catalog — 8 systems × 6 modules

Each ID is permanent for design and saves. The source column identifies a fictional approved supplier/education zone; the puzzle column describes the game's safe virtual learning interaction. Every module has its own inspectable 3D model, short general function card (Urdu and English), acquisition milestone and visible pending/obtained/assembled status. Obtainable units may be delivered as a sealed kit; no real sourcing specification or actual construction sequence is implied.

### Group A — Fuselage / بنیادی باڈی (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| A01 | Body frame | Supports the aircraft's body | Metal Works: identify structural versus cosmetic sample cards |
| A02 | Bulkhead set | Separates/supports structural sections | Metal Works: match cross-section silhouettes |
| A03 | Stringer/longitudinal member set | Supports body structure along its length | Metal Works: pattern completion on a toy structural model |
| A04 | Fuselage exterior panels | Create the outer body surface | Materials Lab: compare general properties of aluminum, steel and composite sample icons |
| A05 | Cabin floor structure | Supports the cabin interior | Workshop supply depot: distribute fictional cargo weights on a training diagram |
| A06 | Door/window frame set | Supports openings in the body | Metal Works: match a labeled frame to shape silhouettes |

### Group B — Wings / پَر (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| B01 | Left wing structural carrier | Represents the left wing structure | Aero Factory: identify left/right model silhouettes |
| B02 | Right wing structural carrier | Represents the right wing structure | Aero Factory: mirrored pattern logic |
| B03 | Spar set | Main lengthwise structural members of the wing | Aero Factory: identify the highlighted member by function |
| B04 | Rib set | Helps give a wing its shape and structure | Aero Factory: sequence abstract shape cards |
| B05 | Wing exterior panel set | Represents wing outer surfaces | Materials Lab: visual surface-quality comparison |
| B06 | Wing strut set | External support on the selected strut-equipped concept | Metal Works: match support icons to annotated toy model |

Structural carriers are game-level collection abstractions, not physical extra assemblies counted on top of actual spars and ribs.

### Group C — Tail & flight-control surfaces / دم اور سمت (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| C01 | Horizontal stabilizer | Helps longitudinal stability | Aero Factory: recognize the horizontal tail surface |
| C02 | Elevator | Helps control pitch | Learning Lab: associate pitch with a short toy-plane animation |
| C03 | Vertical stabilizer | Helps directional stability | Aero Factory: match vertical-tail silhouette |
| C04 | Rudder | Helps control yaw | Learning Lab: arrow-direction matching with a toy plane |
| C05 | Aileron set | Helps control roll | Learning Lab: identify roll versus pitch versus yaw |
| C06 | Flap set | Changes wing lift and drag characteristics | Wind exhibit: compare simplified before/after airflow visualization |

### Group D — Landing gear / زمین پر حرکت اور لینڈنگ (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| D01 | Main landing gear leg set | Supports the airplane on ground | Gear Works: identify load-support icon |
| D02 | Nose gear unit | Supports front of selected tricycle concept | Gear Works: match front/side silhouette |
| D03 | Main wheel assemblies | Allow ground movement | Wheel Works: shape/symmetry classification |
| D04 | Nose wheel assembly | Supports front ground movement | Wheel Works: crate label reasoning |
| D05 | Brake module | Helps slow ground movement | Learning Lab: friction concept matching with toy wheels |
| D06 | Tire set | Contact between wheel and surface | Polymer Works: match flexibility and grip sample cards |

### Group E — Powerplant / حرکت پیدا کرنے کا نظام (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| E01 | Sealed piston engine unit | Produces mechanical power for the propeller | Powerplant Museum: energy-conversion concept quiz, sealed approved game kit |
| E02 | Propeller unit | Provides thrust by moving air | Wind exhibit: match thrust arrow to a toy propeller animation |
| E03 | Engine mount module | Represents support for engine | Powerplant supplier: recognize mounting function on an abstract 3D model |
| E04 | Cowling module | Covers engine area | Powerplant supplier: compare exterior shape cards |
| E05 | Cooling module | Helps manage engine heat | Training lab: compare heat-transfer sample animations |
| E06 | Intake/exhaust educational module | Represents air entry and exhaust flow | Powerplant Museum: arrange labeled input/output concept icons, no real routing or fitting |

The engine kit includes its internal parts/lubrication as a simplified sealed module. Never expose actual internal engine-building, fuel handling, tuning, mechanical tolerances, exhaust routing, fastening or test procedures.

### Group F — Fuel & electrical / توانائی اور بجلی (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| F01 | Fuel tank set | Represents fuel storage | Systems Lab: label a sealed inert model tank |
| F02 | Fuel delivery module | Represents fuel supply to powerplant | Systems Lab: general supply-to-consumer concept animation, no actual configuration |
| F03 | Ignition module | Represents system that initiates combustion | Powerplant Museum: identify an energy-conversion concept card |
| F04 | Battery module | Stores electrical energy | Circuit Center: identify energy storage icon |
| F05 | Charging module | Helps replenish electrical energy | Circuit Center: compare consumption and replenishment using virtual tokens |
| F06 | Electrical distribution/wiring module | Represents transfer of electrical power to systems | Circuit Center: connect abstract matching symbols in a puzzle, no real wiring diagram |

No fuel, battery or electrical work is performed physically by the children; real hazards stay outside the interactive mechanics.

### Group G — Flight controls & instruments / کنٹرول اور معلومات (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| G01 | Control stick/yoke | Pilot input device | Aviation Learning Center: match input to virtual pitch/roll animation |
| G02 | Pedal set | Pilot directional-control input | Training exhibit: recognize left/right motion |
| G03 | Flight-control linkage module | Represents transfer of control input | Learning Center: connect abstract same-color puzzle tiles |
| G04 | Engine-control console | General power-related user input | Simulator exhibit: distinguish purpose of controls on clearly fictional UI |
| G05 | Flight instrument panel | Presents speed, altitude, attitude and other information | Avionics Lab: match instrument names to purpose |
| G06 | Radio/navigation unit | Supports communications and navigation | Avionics Lab: fictional map-direction and message recognition |

### Group H — Cabin, finishing & safety / اندرونی حصہ اور حفاظت (6)

| ID | Module | General purpose | Fictional source and challenge |
|---|---|---|---|
| H01 | Windshield/window set | Clear viewing surfaces | Glass & Polymer Lab: compare transparency samples |
| H02 | Seat set | Supports occupants | Cabin Works: fit a seat silhouette into the cabin illustration |
| H03 | Restraint set | Helps secure occupants | Cabin Works: identify seat belts and safety labels |
| H04 | Aircraft light set | Helps visibility and identification | Circuit Center: match visual purpose cards rather than real wiring |
| H05 | Cabin ventilation module | Represents movement of air in cabin | Cabin Works: general airflow illustration challenge |
| H06 | Hardware and finishing kit | Represents multiple small approved fasteners and protective finishing items | Supply Depot: sort symbolic labels to their purpose (no actual installation parameters) |

Total: **48 modules**. Paired parts count as one game module where specified. Catalog statuses distinguish "knowledge unlocked", "part obtained", "at workshop", "virtual fit complete" so the player never sees a misleading count. Show 0–48 obtained and 0–48 fitted separately. An optional educational glossary can reveal additional real component names without increasing the mandatory count.

## D. Open-world zones, resources and factory learning

All regions in this level are fictional, inspired by broad industrial and mountain environments. No actual supplier or security-sensitive location is used. World map shows travel time, route cost, optional story prerequisites, cargo capacity, suppliers and known mission offers. Locations are streamed cells and all required zones are available offline after installation.

| Region/facility | What the player learns and finds | Abstract educational technology |
|---|---|---|
| Karakoram Workshop & Village | Mission board, study, journal clues, basic storage, assembly, mentor | Materials cards, virtual measuring/recognition, model inspection |
| North Metal Works | Group A, B06 and some hardware | General metal properties, forming/shaping as a visual exhibit, quality comparison |
| Aero Factory and Wind Exhibit | Groups B/C and thrust lessons | General shape, air flow, structural concepts, abstract shape-forming/inspection mini-games |
| Gear & Wheel Works | Group D | Mechanical support, friction, rubber/metal property demonstration |
| Powerplant Museum/Supplier | Group E plus sealed systems units | Energy transformation, thrust and heat-management concepts |
| Circuit Center & Avionics Lab | Groups F/G and H04 | Low-voltage concepts demonstrated with graphical symbols, sensors, instrumentation, electrical energy |
| Glass/Polymer & Cabin Works | Group H | Transparency, flexibility, material properties, comfort/safety |
| Port/Depot and Transit Hub | Authorized supplier pickup, packaging and transport | Manifests, inventory, fictional shipping and budget planning |
| Aviation Learning Center / Training Airfield | Knowledge missions, safe virtual inspection and eventual arcade first flight | Four forces, navigation concepts, virtual civil aviation safety |

Common factory mission flow (fictional game logic):
- Learn the component's name and general job from a mentor or display.
- Find an approved supplier on the journal map, choose a travel method, gather fictional resource tokens or qualify for a sealed game kit, and compare displayed cost/reward.
- Visit the site safely under supervision. Watch a short optional local animated overview of the general material/manufacturing category (shaping, molding, electronics assembly, testing) from the visitor area. No machine settings, process recipes or real construction tolerances are provided.
- Solve an inspection/shape/material/property/logic mini-game. If failed, give feedback/hints, repeat, or take a valid alternative route. Earn a stamped fictional delivery card.
- Order, collect or win the corresponding game module, transport it with a suitable fictional cargo slot, and receive it at the workshop. Do not treat ordinary raw metal or found components as real aviation-grade material. Children themselves are never shown operating hazardous machinery.
- Each module has a small educational animation and knowledge entry. Reuse visuals across groups at Lite quality; no need to reproduce every industrial machine individually.

Resource categories are symbolic: aluminum/metal sample tokens, composite/fabric sample cards, rubber/polymer, clear glazing, electrical/circuit tokens, general workshop supplies, sealed specialist kits and game credits. No actual measurements, chemical recipes, wiring/fastening details, ingredient ratios, tool settings or instructions for making a flightworthy airplane.

## E. Free-choice missions, economy and transportation

### Economy rules
- Use earned in-game **SkyCredits**, not real money, gambling or paid shortcuts. Start with a small mentor grant (illustrative 600 credits, to be balanced). Clear price labels for fares, authorized rentals, vehicle purchase, cargo freight, contract/order fees and optional cosmetic items. Study and service missions may award a part directly or reduce its game cost.
- Proposed sample rewards (provisional): lesson/quiz 40–100; approved small delivery 100–180; multi-step research 150–300; science-fair/logic contest 200–350; factory contract 200–400 or one module; mentor grant/loan alternative where necessary. Costs and rewards must be tuned so no essential module requires repetitive grinding or one particular mission.
- Illustrative route choice: a delivery worth 180 credits, bus fare of 20 and cargo charge of 90 leaves 70 net; choosing a grouped shipment or free study award may be better. Show total cost before confirming; no trap choices or irreversible bankruptcy. A free fallback travel method/mentor help is always available when broke.
- Offers are local and deterministic offline; track quest completion and avoid infinite reward duplication. Replay for learning/practice, with repeatable rewards balanced. No forced ads, accounts, online bidding or paid virtual currency. Optional future free updates are manual only.

### Mission types (mix study, action, story and strategy)
| Type | Example | Reward |
|---|---|---|
| Study | Match parts to functions, airflow and energy concepts | Credits, knowledge stamp, supplier discount |
| Community service | Help an adult sort nonhazardous cargo labels, deliver a package with approved transport | Credits or module |
| Logic mystery | Compare harmless witness clues and records about the missing journal page | Story clue, suggested destination |
| Factory challenge | Identify mismatched symbolic quality card | Part collection authorization |
| Transport challenge | Choose time/capacity/cost-efficient route or complete a safe arcade course | Credits or delivery waiver |
| Friendly competition | Timed or untimed science fair, model-plane competition, skill course or nonviolent racing on designated track | Token/credits |
| Trading | Compare authorized vehicle offers, sell owned in-game vehicles/items, choose freight contracts | Budget strategy |
| Recovery side story | An antagonist misplaces or steals a harmless clue; return it with a mentor by solving symbolic evidence puzzles | Reputation and reward |
| Vault challenge | Optional authorized puzzle exhibition with a fictional bank-themed vault set | Contest credits; alternative to other jobs |

### Bank-mystery thrill option — Vault of Patterns
The main adventure is suitable for children. A bank-themed caper/mystery scene can provide tension, suspense, powerful choices and cinematic security imagery while remaining a wholly fictional, authorized **science-fair escape-room contest**. A story may mention a fictitious theft by an antagonist and the heroes' peaceful recovery of a clue with responsible adults, but they do not rob a real bank, threaten people or earn money from theft. The game never teaches or rewards real lock-breaking, security bypass, surveillance avoidance, entry-point exploitation, alarm disabling, escape routes, violent intimidation or carjacking.

- The contest host grants permission; a clearly fake puzzle chamber uses fantastical colored symbols, light paths, riddles and logic sequences, with theatrical alarms and an optional countdown that can be turned off. Win by solving a self-contained abstract puzzle, not by defeating a real lock or realistic security mechanism. Earn a predetermined contest prize equal to a comparable lawful mission.
- The player can choose **Vault of Patterns**, **Delivery Contract**, **Research Scholarship** or **Friendly Engineering Contest**. All are valid routes to the same budget/part progression; the vault is completely optional.
- Mild suspense and mystery are conveyed by rain, distant sound, mysterious notes, a ticking fictional puzzle timer, atmospheric light and story revelations. No jump scares, graphic harm, real-world robbery plans, realistic bank layouts or instructions to evade authorities.

### Vehicles and journeys
- Start on foot at workshop/village. Later use bus, freight pickup, rented/owned car, rail/coach and authorized cargo vehicle; long-distance journeys use a compact animated map transition. Adult NPCs handle road transport in the child story. The player may control safe fictional arcade driving on a supervised closed course or vehicle mini-game; no real-world driving training or driving without permission.
- Buy, rent, borrow with authorization, return and trade owned vehicles; transport cargo based on slots and cost. If a story has a vehicle theft or chase, represent the incident through noninstructional cutscenes and a stylized nonviolent recovery/observation puzzle with adults. No stealing vehicles, realistic theft mechanics, attack, police evasion, or reward for harm.
- Provide free route/mentor help so a player without credits cannot be stranded. Route selection considers destination, affordability, cargo and mission access; travel challenges never hide ways to resume core story.
- On Lite, map travel between cells, fewer decorative vehicles, simpler traffic and low-detail background props; preserve identical missions and choices. On High/Ultra, optional richer traffic/background movement and scenery.

## F. Virtual workshop assembly and educational progression

1. Journal modules start available from the outset, then researched, ordered, collected, delivered, fitted and virtually checked. Duplicate items are prevented by ID; any lost/damaged fictional load can be recovered through a free retry or mentor support. Show both **collected / 48** and **fitted / 48**.
2. At the workshop, select a collected module card, inspect a rotatable stylized 3D representation and learn its general purpose. The virtual model highlights a broad color-coded semantic destination (aircraft body, wing, tail, ground system, propulsion, cockpit, etc.).
3. Use swipe/rotate/select to match the symbol and silhouette in a deliberately simplified, non-engineering game slot. The correct virtual answer snaps into a harmless animation showing broad exterior conceptual location. Incorrect choices receive explanation and retry. Do not show actual manufacturing diagrams, exact connection geometry, joint layout, real equipment settings, measurements, torque, fastening sequences, fuel/electrical routing or steps sufficient for construction outside the game.
4. Show high-quality before/after exterior preview; on Lite use reduced meshes, texture variants and a lightweight static preview when not actively inspecting. One educational model at a time; stream unloaded modules from local install. Mark a module complete only after the puzzle feedback is presented.
5. A fictional mentor-approved virtual checklist confirms all 48 game modules, completed lessons and abstract quality checks. It is an in-game achievement, never real-world airworthiness certification. Unlock the safe virtual training-airfield chapter and arcade first-flight challenge under mentor guidance.
6. Player choices affect optional route, cost, credits, clues, reputation and quiz difficulty, not real part correctness or access to essential story. Provide structured data design for each mission and module (ID, title, region, prerequisites, allowed routes, hint, reward, costs, save status, education card, Lite asset variant); no code during planning.

## G. Level 01 milestone map and design-status register

| Milestone | Content | Status |
|---|---|---|
| L01-00 | Opening, main menu, story and first educational puzzle | Scene 01 poster and detailed design drafted; no implementation |
| L01-01 | Map, journal, economy, first supplier and transport | Design specified in campaign 2.0, implementation pending|
| L01-02 | Body modules A01–A06 (6/48) | Design specified in campaign 2.0, implementation pending |
| L01-03 | Wing modules B01–B06 (12/48) | Design specified in campaign 2.0, implementation pending |
| L01-04 | Tail/control modules C01–C06 (18/48) | Design specified in campaign 2.0, implementation pending |
| L01-05 | Landing gear D01–D06 (24/48) | Design specified in campaign 2.0, implementation pending |
| L01-06 | Powerplant E01–E06 (30/48) | Design specified in campaign 2.0, implementation pending |
| L01-07 | Fuel/electrical F01–F06 (36/48) | Design specified in campaign 2.0, implementation pending |
| L01-08 | Flight control/instrument G01–G06 (42/48) | Design specified in campaign 2.0, implementation pending |
| L01-09 | Cabin/safety H01–H06 (48/48) | Design specified in campaign 2.0, implementation pending |
| L01-10 | Virtual assembly, inspection and final tutorial flight | Design specified in campaign 2.0, implementation pending |

This table is a proposed progression, not a rigid real aircraft assembly order. Some areas and modules can be collected in another valid order, missions can branch, and required educational dependencies must remain comprehensible. **There are zero completed playable levels and zero implemented scenes.** See the campaign below for the current design register and detailed missions.

## H. New blueprint quality and offline acceptance
For every factory, supplier, mission, route and puzzle, specify its expected learner outcome, optional hint, safe failure/retry, cost and alternative, local assets, Lite representation and save checkpoint. All mandatory content and alternatives are part of the initially installed offline game. Preserve user-visible total collected/fitted counts and credit ledger across region changes and app restart. Verify actual first-level download/installed size and real-device memory before any marketing promise; concept posters are documentation only. No source code, builds, implementation or actual playable content in this phase.

## I. Research references (official educational/general sources, reviewed 2026-12-31)

1. [NASA — Airplane Parts and Function](https://www.nasa.gov/aeronautics/aeronautics-stem/bga/airplane-parts-and-function/) — general aircraft parts and control surfaces.
2. [NASA — Parts of an Airplane, Grades K–4](https://www.nasa.gov/wp-content/uploads/2023/06/parts-of-an-airplane-k-4.pdf) — child-appropriate part recognition and learning.
3. [FAA — Pilot’s Handbook of Aeronautical Knowledge, aircraft construction overview](https://www.faa.gov/regulationspolicies/handbooks_manuals/aviation/phak/chapter-3-aircraft-construction) — major aircraft structural categories.
4. [FAA — Flight Controls](https://www.faa.gov/regulationspolicies/handbooks_manuals/aviation/phak/chapter-6-flight-controls) — general control-system terminology.
5. [FAA — Aircraft Systems](https://www.faa.gov/regulationspolicies/handbooks_manuals/aviation/phak/chapter-7-aircraft-systems) — general system terminology.
6. [FAA — Flight Instruments](https://www.faa.gov/regulationspolicies/handbooks_manuals/aviation/phak/chapter-8-flight-instruments) — general instrument categories.
7. [FAA — Amateur-Built Aircraft Airworthiness Certification](https://www.faa.gov/aircraft/gen_av/ultralights/amateur_built/aw) — explains why real aircraft require formal approval and inspection; cited for distinction from in-game virtual checks.

These links are for the design team's factual grounding, not a real-world construction or flight tutorial to be embedded in children's gameplay. All in-game mission economics, counts and sequences are fictional design proposals.


<a name="campaign"></a>

![SKYCRAFT • وادی، کردار، جہاز اور پہلی پرواز](Designs/Posters/03-First-Flight-Atlas.png)

[اصل تصویری نقشہ اور کردار](Designs/Posters/03-First-Flight-Atlas.png) · PNG SHA-256 `c5ba97c5f58f82b1ee2af09c56b743189ab80759682a7ede46109422a73080ac`

# SKYCRAFT • مکمل مہم اور ڈیزائن 2.0

**منصوبے کی حد** — پہلی آف لائن ریلیز کی مکمل کہانی ایک چھوٹے سول جہاز کی پہلی پرواز تک ہے۔ آزاد سفر پہلے دن سے دستیاب ہے۔ بعد کے لیے تین اضافی مہمات کی تجویز ہے۔ ذیل کے نام، قیمتیں، نتائج اور وقت ڈیزائن کے فیصلے ہیں۔ صارف کی منظوری، قابلِ کھیل نمونہ اور فون پر جانچ ابھی باقی ہیں۔ جہاں پرانے خاکے میں مختلف اعداد ہوں وہاں یہ جدول استعمال ہو گا۔

## 01–02 | کردار اور کہانی

پہلی پہیلی کے بعد ایان پرانی ڈائری روشنی کے سامنے کرتا ہے۔ غائب صفحے کے نیچے والے کاغذ پر ایک پر، تین نقطے اور نیلے صندوق کا دبا ہوا نشان نظر آتا ہے۔ اسی وقت ڈاکیا ایک لفافہ دے جاتا ہے جس پر وہی تین نقطے ہیں۔ زارا کا سوال پوری کہانی کی بنیاد ہے۔ «اگر صفحہ چوری ہوا تھا تو کوئی ہمیں اس تک پہنچنے کا راستہ کیوں بھیجے گا؟»

| کردار | سامنے، پہلو اور پشت سے پہچان | حرکت، آواز اور کھیل میں کردار |
|---|---|---|
| ایان | بکھرے گہرے بال، گرم رنگ کی جیکٹ، پٹے پر گول بیج، پشت پر بیگ | سوچتے وقت بیج چھوتا ہے۔ چیز گھما کر دیکھتا ہے۔ جلد نتیجہ نکالنے کی عادت آخری منظر میں بدلتی ہے۔ |
| زارا | فیروزی جیکٹ، پہلو میں تھیلا، پشت پر ترچھا پٹا | ڈائری کھولتی ہے، ثبوت کا فرق بتاتی ہے۔ اس کا پورٹریٹ دبانے سے اشارہ ملتا ہے۔ |
| استاد رحیم | روایتی ٹوپی، چاندی جیسی داڑھی، اون کی واسکٹ، پشت پر کڑھائی | ہتھیلی سے راستہ دکھاتے ہیں۔ نرم آواز، سفر اور واپسی میں مدد۔ |
| مہر، سپلائر | زرد اسکارف، کندھے پر رجسٹر، پیچھے گول ڈاک نشان | مہر لگانے سے پہلے دو رسیدیں دکھاتی ہیں۔ سامان اور کرایوں کی ذمہ دار۔ |
| بلال، مکینک | نیلی وردی، گول چشمہ، پشت پر پہیے کی کڑھائی | کھلونا پہیہ گھما کر سوال کرتے ہیں۔ غلطی پر دوسرا نمونہ دیتے ہیں۔ |
| ڈاکٹر حنا، ماہر | سفید کوٹ، سبز قلم، پیچھے پروں کا بیج | نمونوں کا فرق دکھاتی ہیں۔ آخری معائنے میں بچوں سے وجہ پوچھتی ہیں۔ |
| سمیر، مقابل ٹیم کا بچہ | سرخ ٹوپی، نیلی ڈائری، پشت پر پتنگ کا نشان | شروع میں نظریں چراتا ہے۔ آخر میں اپنی غلطی تسلیم کرکے ثبوت ملانے میں ساتھ دیتا ہے۔ |

ہر کردار کے لیے سامنے، دائیں، پشت اور تین چوتھائی زاویے، خوشی، حیرت، شک، سوچ اور اطمینان کے تاثرات درکار ہیں۔ گفتگو میں ایک وقت میں ایک بولنے والا، دوسرے کا ردعمل اور واضح اردو سب ٹائٹل ہو۔ ایک ہی لباس اور چہرے کی شناخت تمام علاقوں میں برقرار رہے۔ پوسٹر رنگ اور انداز کا حوالہ ہے۔ حتمی ماڈل شیٹس پروڈکشن میں بنیں گی۔

## 03–05 | دنیا، مقامی نقشہ اور سفر

### مہم کا نقشہ

```mermaid
flowchart TD
 W["قراقرم ورکشاپ"] --- V["گاؤں • مہر"]
 V --- M["شمالی دھات گھر A"]
 M --- B["ہوا کی نمائش B C"]
 M --- D["پہیوں کی فیکٹری D"]
 B --- P["ساحلی بندرگاہ"]
 D --- P
 P --- E["توانائی میوزیم E"]
 P --- F["سرکٹ لیب F G"]
 P --- H["کیبن ورکس H"]
 W --- T["تربیتی میدان"]
 P --- W
```

### گاؤں میں پیدل راستے

```mermaid
flowchart LR
 Home["گھر • محفوظ مقام"] --- Yard["صحن • آغاز"]
 Yard --- Desk["میز • ڈائری"]
 Desk --- Bench["ورچوئل بینچ"]
 Bench --- Rack["سامان کا ریک"]
 Yard --- Square["چوک • بس"]
 Square --- Shop["مہر کا کاؤنٹر"]
 Square --- School["سائنس میلہ"]
 Shop --- Store["گودام • رسید"]
 Store --- Rack
```

راستے دونوں طرف کھلے ہیں۔ ایک ہی علاقے میں آزاد پیدل تلاش ہوگی۔ دور کے سفر پر کھلاڑی منزل، وقت، کرایہ اور سامان کی جگہ دیکھ کر تصدیق کرے گا۔ سطحیں مقامی فائلوں سے باری باری کھلیں گی۔ پہاڑی اور ساحلی خطے خیالی ہیں۔ نقشے پر ہر مقام پر آزاد سفر اور اختیاری کام الگ دکھائیں۔ قابلِ رسائی فہرست نقشے کا متبادل ہے۔

| سواری | فی سفر کریڈٹ | صندوق | فیصلہ |
|---|---:|---:|---|
| پیدل یا استاد کی شٹل | 0 | 1 | ہر منزل کے لیے مفت، مختصر منظر چھوڑ سکتے ہیں |
| بس | 20 | 2 | چوک سے علاقائی اسٹاپ |
| ریل | 40 | 4 | پہاڑ سے ساحل تک |
| کرائے کی پک اپ | 70 | 6 | ایک سفر، منزل پر خود واپس |
| اپنی وین | 480 خرید، 240 فروخت | 6 | ہر سفر مفت، فروخت سے پہلے سامان ریک پر منتقل |
| مال برداری | 15 فی صندوق | 6 | کھلاڑی وہیں رہتا ہے، سامان گھر پہنچتا ہے |

سڑک پر بڑا کردار ڈرائیور ہے۔ بند ٹریک کے اختیاری کھیل میں کھلاڑی بائیں یا دائیں موڑتا ہے، رفتار خود سنبھلتی ہے۔ تین ڈاک نشان ترتیب سے لینے پر 100 کریڈٹ۔ نشان چھوڑنے پر اسی موڑ سے دوبارہ شروع کریں۔ کسی گاڑی کا مالک ہونا لازم نہیں۔

## 06 | پہلا معاہدہ • The First Contract

یہ مثال نئے پروفائل کے لیے ہے۔ سابقہ کھلاڑی کی اصل گنتی برقرار رکھیں۔

| منظر | منظرنامہ اور مکالمہ | کھلاڑی کا فیصلہ اور محفوظ نتیجہ |
|---|---|---|
| 01A | میز پر لفافہ۔ رحیم کہتے ہیں «یہ چھ سو کریڈٹ تم دونوں کے ہیں۔ پہلے دیکھو سفر کے بعد کتنے بچیں گے۔» | لفافہ کھولیں۔ ایک مرتبہ 600 ملیں۔ نئے پروفائل کے جرنل میں 0/48 اور پہلا نشان ظاہر ہو۔ |
| 01B | زارا کہتی ہے «وہی نشان مہر کی دکان پر بھی ہے۔ چلو پہلے ان سے پوچھیں۔» | چوک سے پیدل جائیں یا نقشے کی فہرست کھولیں۔ زارا کا نشان دوبارہ راستہ دکھائے۔ |
| 01C | مہر کہتی ہیں «ایک ہی صندوق پر دو رسیدیں ہیں، صرف رنگ سے فیصلہ مت کرنا۔» | نیلا، پر، تین نقطے منتخب کریں۔ دوسری نیلی رسید پر دو نقطے ہیں۔ درست جوڑی سے شمالی دھات گھر کا سراغ ملے۔ |
| 01D | بورڈ پر چار راستے۔ ایان پوچھتا ہے «اگر ہم کرایہ بچائیں تو کیا دو صندوق ساتھ لا سکتے ہیں؟» | ایک پیشکش کا انتخاب یا مفت شٹل کا استعمال۔ پیشکش بدلنے سے پہلے رقم نہیں کٹے گی۔ |
| 01E | دھات گھر میں حنا ایک کھلونا ڈھانچہ اور آرائشی پٹی دکھاتی ہیں۔ | سہارا دینے والا ڈھانچہ چنیں، A01 حاصل کریں۔ واپس ریک پر جمع کریں۔ 1/48 حاصل، 0/48 نصب۔ |
| 01F | شفاف ماڈل پر ڈھانچے کا سایہ۔ زارا کہتی ہے «اب اس کے اندر چھپا نشان دیکھو!» | باڈی کی جگہ ملائیں۔ 1/48 نصب، باقی کارڈ دکھائیں اور نیلے صندوق کی تصویر محفوظ کریں۔ |

**چار آزاد راستے** — مطالعے میں پر، پہیے اور پروپیلر کے کام ملانے پر 80۔ ترسیل میں ایک اور دو صندوق والی دو رسیدیں چار جگہ والی ریل میں بھیجنے پر 160۔ سائنس میلے میں دو یکساں عکس چننے پر 200۔ فرضی والٹ مقابلے میں دائرہ، مثلث، مثلث، دائرہ، مثلث کے بعد مثلث رکھنے پر 200۔ ہر مقابلے کے بعد اگلا اختیاری چیلنج مشکل ہو۔ پہلی ادائیگی فی مشن صرف ایک بار ہو۔ والٹ یا کسی بھی مقابلے کو چھوڑ کر پوری مہم مکمل ہو سکتی ہے۔

**عقل کی آزمائش** — Explorer میں دو انتخاب اور مثال، Engineer میں تین اور ایک غیر متعلق اشارہ، Expert میں چار اور دو شرائط۔ پہلی غلطی پر فرق نمایاں کریں، دوسری پر ایک غلط انتخاب ہٹائیں، تیسری پر زارا وجہ سمجھا کر مشترکہ حل کروائے۔ وقت بند کرنا، دوبارہ سننا اور مشکل تبدیل کرنا مفت ہے۔ اعتماد کا ایک ستارہ ہر علاقے میں ایک اختیاری خدمت پر ملے گا۔ تین ستاروں پر نیلے رنگ کا جہاز اور چھ پر یادگاری اسکارف کھلے گا۔

## 07–10 | آٹھ علاقوں کے معاہدے، مواد اور نتائج

ہر قطار میں پہلے سے درج چھ شناختی نمبروں کا استعمال ہو۔ مقامی شاخ میں متعلقہ نمونوں کا کاؤنٹر موجود ہوگا۔ مثلاً D06 کے لیے پولیمر کا نمونہ پہیوں کے مرکز میں ملے گا۔ دوسرے علاقے میں سفر کے بغیر بھی یہ کاؤنٹر کھلا رہے گا۔ ہر گروپ میں چھ کارڈ اپنی مرضی کی ترتیب میں حاصل ہوں گے بشمول A01۔ ہر درست کارڈ پر ایک صندوق ملے گا۔ چھ کے چھ ریک تک پہنچتے ہی گروپ مکمل ہوگا۔ نصب کرنا ساتھ ساتھ یا آخر میں ممکن ہے۔

| معاہدہ | دستیابی، کردار اور منظر | جمع کرنے کے لیے مواد اور مشاہدہ | چھ صندوق ملنے پر کہانی کا نتیجہ |
|---|---|---|---|
| A • کاغذ پر سایہ | حنا، شمالی دھات گھر | دھات اور مرکب مادے کے کارڈ، شیٹ کو شکل دینے کی خاموش نمائش | رسید کے نیچے سمیر کا نام، ہوا اور پہیوں کے راستوں کی تجویز |
| B • آئینے کا پر | زارا، ہوا گھر | ہلکی شیٹ اور ریشے کے نمونے، سانچے اور معائنے کی جھلک | آدھا پتنگ نشان اور C کا اشارہ |
| C • ہوا کا خط | رحیم، ہوا گھر کی بالکونی | کپڑے کی پٹی، ہوا کے تیر، ماڈل کی حرکت | بندرگاہ کے ریکارڈ میں صندوق کی تصویر |
| D • گم شدہ پہیہ | بلال، پہیہ گھر | ربڑ اور دھات، سانچے سے بنے کھلونا پہیوں کی نمائش | مہر کی دوسری رسید، بندرگاہ تک متبادل راستہ |
| E • خاموش انجن | بندرگاہ سے میوزیم | بند ماڈل، توانائی اور حرارت کے کارڈ، معائنہ | بارش کی ریکارڈنگ میں سمیر کی آواز «کاغذ بچاؤ!» |
| F • بجھتی روشنی | حنا، سرکٹ مرکز | علامتی توانائی ٹوکن، سینسر کی نمائش | پرانی تصویر روشن، صندوق پر پتنگ کا نشان، G کا سراغ |
| G • غلط سمت | زارا، آلات کی لیب | سمت، پیغام اور ڈسپلے کارڈ، ورچوئل آلات | تصویر کا نمبر ۳ اور گودام کی رسید ایک ہی خانے سے ملتے ہیں |
| H • نیلا صندوق | مہر، کیبن ورکس | شفاف نمونے، کپڑا، ہوا کی جالی، مولڈنگ اور بصری جانچ | نیلے صندوق کی امانت رسید، تمام گروپ مکمل ہونے پر آخری ملاقات |

مواد کی ہر جوڑی نمائش کے دو نشان زدہ مقامات سے مفت ملے۔ راوی عمومی خاصیت بتائے۔ درست نمونہ متعلقہ کارڈ پر رکھیں، مختصر نمائش دیکھیں یا چھوڑیں، پھر ذیل کی پہیلی حل کریں۔ نمونوں کا دوبارہ استعمال مفت ہے۔ کوئی لازمی پرزہ صرف خریدنے سے مکمل نہیں ہوگا۔ کھلاڑی آرڈر کی فیس 30 دے یا اسی کاؤنٹر پر متعلقہ مادہ دوبارہ پہچان کر مفت تعلیمی واؤچر لے۔ تعارفی A01 مفت ہے۔ ہر گروپ پر 200 ایک بار۔ واؤچر نقد رقم میں تبدیل نہیں ہوتا۔

### پہیلیوں کی جواب نامہ شیٹ

پچھلے کیٹلاگ میں ہر نمبر کا نام، مقصد اور مقام دیا گیا ہے۔ ذیل میں اسی ترتیب سے درست جواب یا اسکرین پر کامیابی کی قابلِ جانچ شرط ہے۔ حروف اور علامتیں آواز میں بھی بیان ہوں۔

| گروپ | 01 | 02 | 03 | 04 | 05 | 06 |
|---|---|---|---|---|---|---|
| A | سہارا، آرائش نہیں | گول خاکے پر گول سیکشن | لمبا، چھوٹا، لمبا کے بعد چھوٹا | دیے گئے کارڈ پر یکساں حجم میں فولاد کے مقابلے میں ہلکی ایلومینیم مثال | ۳،۲،۱ کو دو برابر خانوں میں ۳ اور ۲+۱ | مستطیل دروازے پر ہم شکل فریم |
| B | پائلٹ کے رخ سے بایاں | بائیں کی عکس نما دائیں شکل | لمبا بنیادی سہارا | چھوٹی سے بڑی تین شکلیں | دکھائی گئی مثال کے برابر ہموار کارڈ | ترچھے سہارے کا نشان |
| C | دم کی افقی سطح | ناک اوپر نیچے کی حرکت | کھڑی دم | ناک دائیں مڑنے کا تیر | دونوں طرف جھکاؤ والی حرکت | بدلی ہوئی ہوا کی تصویر کو اسی حالت سے ملائیں |
| D | زمینی سہارا | اگلے حصے کا خاکہ | یکساں بڑے پہیوں کی جوڑی | ایک اگلا پہیہ، ایک دائرے کی رسید | کھردری سطح پر کھلونا پہلے رکا | لچکدار گرفت والا ربڑ کارڈ |
| E | توانائی سے گھومنے کی حرکت | کھلونا آگے، ہوا پیچھے | انجن کے سہارے کا نشان | بیرونی غلاف | دونوں تصویروں میں حرارت باہر جانے والا تیر | اندر آتی ہوا اور باہر جاتی گیس کے الگ نشان |
| F | ذخیرے کا نشان | ذخیرے سے استعمال تک حرکت | چنگاری والا تعلیمی کارڈ | بیٹری | ۵ میں ۲ خرچ اور ۱ واپس، جواب ۴ | ستارہ بہ ستارہ، چاند بہ چاند |
| G | جھکاؤ کی حرکت اور کنٹرول کی تصویر | بائیں اشارے کا بایاں عکس | یکساں نقش کے تین جوڑے | طاقت کی تبدیلی کا کارڈ | بلندی کا آلہ اور بلندی | شمال اوپر ہو تو مشرق دائیں |
| H | واضح منظر والا شفاف نمونہ | نشست کی ہم شکل جگہ | پٹے کا حفاظتی نشان | روشنی اور نظر آنے کا نشان | تازہ ہوا کا تیر | باقی علامتی سامان کو چھوٹے لوازمات کے خانے میں رکھیں |

**حساب کی جانچ** — 600 سے آغاز، مفت سفر، 47 واؤچر اور آٹھ انعامات کے بعد 2,200 بچیں گے۔ تمام 47 فیسیں دینے اور مفت سفر کی صورت میں 790 بچیں گے۔ ایک گروپ کے آخر میں سب سے زیادہ 180 فیس دینے سے پہلے بھی مفت متبادل دستیاب ہے۔ اختیاری خریداری سے پہلے رقم، باقی رقم اور سامان کی جگہ دکھائیں۔ خرچ کی تصدیق، رسید اور ریک کا ریکارڈ ایک ہی مرتبہ محفوظ ہوں۔

### آخری معمہ • بارش والی رات

کہانی میں آٹھوں مہریں ملنے اور آخری ملاقات منتخب کرنے پر بندرگاہ پر بادل گرجتے ہیں۔ تین صندوق نظر آتے ہیں۔ پہلے پر پرندے کا نشان اور تین نقطے، دوسرے پر جہاز کا پر اور دو نقطے، تیسرے پر جہاز کا پر اور تین نقطے ہیں۔ ترتیب ہر بار بدل سکتی ہے۔ بچہ ڈائری کا عکس رسید پر چڑھاتا ہے۔ دونوں نشان ملنے پر مہر امانت کھولتی ہیں۔ سمیر کا سرخ ٹوپی والا سایہ نمودار ہوتا ہے۔

> ایان — «تمہارا نام رسید پر تھا۔ میں سمجھا تم نے صفحہ چرایا ہے۔»  
> سمیر — «چھت ٹپک رہی تھی۔ میں نے بھیگا صفحہ سوکھنے کے لیے رکھا تھا۔ میلے کا صندوق اسی دن ساحل چلا گیا۔ مجھے پہلے ہی بتا دینا چاہیے تھا۔»  
> زارا — «تو لفافہ تم نے بھیجا تھا؟»  
> سمیر — «ہاں۔ میرے پاس صرف رسید کی نقل تھی۔»  
> رحیم — «اب ذرا کاغذ پلٹ کر دیکھو۔»

صفحے کی پشت پر پرانی وادی اور تین سنہری دائروں کی تصویر ہے۔ سامنے «ہماری پہلی پرواز» کے نیچے پوری ٹیم کے دستخطوں کی خالی جگہ ہے۔ کھلاڑی سمیر کو پہلے دستخط کی دعوت دے یا پہلے خود کرے۔ دونوں صورتوں میں پوری ٹیم شامل ہو۔ کوئی اصلی نام درج نہ کروایا جائے۔ ڈائری مستقل بحال ہو اور مفت واپسی کھلے۔

## 11–14 | ورکشاپ، معائنہ اور پہلی پرواز

### موبائل اسکرینوں کی ترتیب

```text
┌──── WORKSHOP ───────────────────────────────────┐
│ Journal  31/48     Fitted  24/48      Pause   │
│ A B C D E F G H   │ Rotating model  │ Purpose │
│ Outstanding only  │ Outline + icon  │ Listen  │
│ Return to rack    │ Match           │ Hint    │
└─────────────────────────────────────────────────┘
┌──── INSPECTION ─────────────────────────────────┐
│ Inventory    48/48  │ Missing IDs → journal   │
│ Fitted       47/48  │ H05 → focus model      │
│ Journal       ✓     │ Review recovered page   │
│ Lessons       8/8   │ Return to workshop      │
└─────────────────────────────────────────────────┘
┌──── VALLEY FLIGHT ──────────────────────────────┐
│ Gate 2/3          Next ◇          Camera  II  │
│             sky / horizon / valley            │
│   steer          trainer silhouette   assist  │
└─────────────────────────────────────────────────┘
```

**ورکشاپ** — ایک وقت میں ایک ماڈل۔ ریک سے منتخب کریں، انگلی سے گھمائیں یا دو تیر استعمال کریں، بڑا نشان چنیں۔ غلط حصے پر زارا اس کا کام بتائے گی۔ درست انتخاب پر مختصر حرکت اور پہلے اور بعد کی شکل دکھائیں۔ ایک نمبر دوبارہ گنتی میں شامل نہ ہو۔ ہر چھ مکمل نصب حصوں کے متعلقہ گروپ پر ایک سوال کی مختصر دہرائی ہو۔ جواب نامے سے اسی گروپ کا 01 کارڈ استعمال کریں۔ مشترکہ حل بھی کامیابی ہے۔

**معائنہ** — 48 موصول، 48 نصب، آٹھ دہرائیاں اور ڈائری کی بحالی ضروری ہیں۔ ہر نامکمل قطار براہ راست متعلقہ کام تک لے جائے۔ آخری سوال میں ڈائری کا جھوٹا لیبل «پہیے ہوا میں لفٹ بناتے ہیں» درست کرکے پر منتخب کریں۔ رحیم کے ورچوئل بیج کے بعد تربیتی میدان کھلے۔ یہ کھیل کے اندر تعلیمی نتیجہ ہے۔

**پرواز** — صبح ہینگر کھلے۔ کھلاڑی آغاز دبائے، مختصر خودکار روانگی کے بعد پیچھے والا کیمرہ متحرک ہو۔ بائیں پیڈ سے افقی اور عمودی سمت، دائیں مدد اور کیمرہ۔ سادہ موڈ میں بلندی خود برقرار رہے۔ ماہر موڈ میں دونوں محور اور اختیاری وقت کا تمغہ ہو۔ اندرونی کیمرہ پورا منظر بند نہ کرے۔ رفتار کھیل خود سنبھالے۔ تین دائرے ترتیب سے پل، جھیل اور ورکشاپ کے اوپر ہیں۔ پہلا موڑ، دوسرا منظر پہچان اور تیسرا دونوں آزمائے۔ دائرہ چھوٹ جائے تو واپس جانے کا روشن نشان، دو بار کے بعد رہنمائی اور ہر وقت آخری دائرے سے بحالی۔ تیسرا عبور ہوتے ہی خودکار واپسی اور ٹیم کا استقبال۔

**اختتام** — ڈائری کی پرانی تصویر اور آج کے منظر کو ایک دوسرے پر رکھیں۔ ایان کہتا ہے «اس صفحے پر تو جگہ اب بھی بچی ہے!» زارا اگلے صفحے پر جزیرہ بناتی ہے۔ ایک مرتبہ 300 کریڈٹ، پہلی پرواز کا بیج اور اپنے تیار جہاز میں آزاد پرواز۔ نتیجہ اسکرین پر 48 پرزے، 8 سبق، منتخب سفر اور اشارے سے سیکھا آخری تصور۔ دوبارہ پرواز، آزاد دنیا یا کریڈٹس۔ اختتام چھوڑنے پر انعام محفوظ رہے۔

## 15 | ماحول اور آواز

| مقام | روشنی اور حرکت | آواز اور نظر آنے والا متبادل |
|---|---|---|
| گاؤں | صبح کی سنہری روشنی، ہلتا جھنڈا | پرندے، ڈاک کی گھنٹی، لفافے کا نشان |
| فیکٹری | روشن وزیٹر گیلری، ماڈل الگ روشن | مدھم مشین، معائنے پر مختصر ٹک، درست نشان |
| ساحل | شام، ہلکی بارش، دور سایہ | بوندیں، صندوق کی کھڑکھڑاہٹ، سمت کا آئیکن |
| ہینگر | نیلی رات سے گرم صبح | دروازے کی آواز، تیاری کی روشن پٹی |
| وادی | صاف آسمان، دور برف | ہوا، ہر دائرے کا الگ نرم اشارہ اور نمبر |

موسم کہانی سے بدلے، موبائل گھڑی سے نہیں۔ بارش کم کرنے پر سراغ باقی رہے۔ گفتگو کے دوران پس منظر ہلکا ہو۔ موسیقی، ماحول، مکالمے اور انٹرفیس کی آواز الگ بند ہوں۔ صرف اصل یا مناسب لائسنس والی آڈیو استعمال ہو۔ اچانک تیز آواز، تیزی سے چمکتی روشنی اور لازمی ہیڈفون سے پرہیز کریں۔

## 16 | اینڈرائیڈ، سیو اور رسائی

- پہلی بار 16 مجوزہ زبانوں میں سے اپنی زبان کا انتخاب، پھر آزاد سفر، کہانی، جاری رکھیں اور ترتیبات۔ دائیں سے بائیں اردو ترتیب میں متن اور بٹن بدلیں، جغرافیائی سمت، جہاز کا رخ اور نمبر برقرار رہیں۔ بڑے حروف، بلند تضاد، رنگ کے ساتھ شکل، بائیں ہاتھ کا موڈ، کم حرکت، بغیر وقت اور کیمرے کی حساسیت دیں۔
- پیدل حرکت میں بایاں پیڈ، دائیں خالی حصے سے کیمرہ، قریب پہنچنے پر ایک واضح فعل۔ ایک ہاتھ کے موڈ میں منزل دبانے سے خود چلنا۔ نقشہ، جرنل، سامان، مدد، توقف اور واپسی ہر فعال علاقے سے میسر ہوں۔ فون کا بیک پہلے اوپر والی کھڑکی بند کرے۔
- تین مقامی پروفائل، ہر ایک کی موجودہ اور پچھلی درست محفوظ حالت۔ پروفائل صرف کارٹون نشان سے منتخب ہوں۔ نئی گیم بھرے خانے کو دوسری تصدیق کے بغیر نہ مٹائے۔ محفوظ حالت میں ورژن، علاقہ، آخری محفوظ مقام، منتخب کہانی، رسیدیں، ہر ID کی حالت، استعمال شدہ انعام، کرنسی، گاڑی، سبق، اشارے، گفتگو اور آخری دائرہ شامل ہیں۔
- سفر کا خرچ، صندوق کی منتقلی اور انعام الگ الگ دوبارہ وصول نہ ہوں۔ مکمل تبدیلی محفوظ ہو تبھی کامیابی دکھائیں۔ بندش کے بعد آخری درست حالت کھلے۔ فائل خراب ہو تو پہلے نقل سے بحال کریں۔ کم جگہ پر واضح پیغام، دوبارہ کوشش اور پرانی محفوظ حالت برقرار رہے۔ نئی اپ ڈیٹ کی منتقلی سے پہلے پرانی نقل رکھیں۔
- پہلی تنصیب کے بعد ہوائی جہاز موڈ میں پہلی اسکرین سے اختتام تک ہر راستہ چلے۔ سرور، اکاؤنٹ، لوکیشن، مائیک، چیٹ، اشتہار، حقیقی ادائیگی اور لازمی آن لائن وقت کی ضرورت نہیں۔ اختیاری مفت مواد والدین کے حصے سے دستی طور پر آئے۔ ناکام اپ ڈیٹ موجودہ مہم پر اثر نہ ڈالے۔
- سیکشن 5 اور 5A کے بجٹ نافذ رہیں۔ 250 MB کے مکمل کمپریسڈ Lite ہدف کی مجوزہ تقسیم میں بنیادی نظام 55، علاقائی مناظر 65، کردار اور جہاز 45، آواز 35، مینو اور زبان 15، پہیلیاں 10 اور محفوظ گنجائش 25 MB ہے۔ ابتدائی پیکیج اس مجموعے میں شامل ہے۔ پوسٹرز اور دستاویزات گیم میں شامل نہ ہوں۔ ایک وقت میں ایک فعال علاقہ، مشترکہ مواد اور پہلے سے تیار روشنی۔ 1 GB ہدف کی تصدیق حقیقی ڈیوائس ٹیسٹ سے ہوگی۔
- فون گرم ہونے یا میموری کم ہونے پر پہلے دور کی سجاوٹ، عکس، ٹریفک اور اضافی آواز کم ہوں۔ اگلے مرحلے میں اندرونی ریزولوشن اور منظر کی حد کم ہوں۔ متن، سوال، سراغ، ضروری کردار، محفوظ حالت اور ٹچ درست رہیں۔ بہتر کارکردگی کچھ دیر قائم رہنے پر ایک وقت میں ایک تبدیلی واپس ہو۔

## 17 | پہلی پرواز کے بعد

پہلی مکمل کہانی میں اختتام موجود ہے۔ اضافی مہمات کا مجوزہ آرڈر نیچے ہے۔ ہر مہم کے اپنے الگ تمغے ہیں۔ پہلے جہاز کے 48 کارڈ دوبارہ جمع نہیں کرنے ہوں گے۔ یہ توسیعات پہلی ریلیز کی لازمی جگہ میں شمار نہیں ہوتیں۔

| مہم | سفر اور مسئلہ | کھیل کے تین مرحلے | نتیجہ |
|---|---|---|---|
| 02 • جزیرے کی ڈاک | ساحل، چھوٹا جزیرہ، جھیل۔ دو بستیوں کی ڈاک بدل گئی۔ | ڈاک کی تصویریں ملائیں، چار خانوں میں ۱+۳ اور ۲+۲ کی دو کھیپیں بنائیں، خیالی سمندری جہاز سے دو منزلیں تلاش کریں۔ | ڈاک کا نقشہ بحال، جھیل میں آزاد پرواز اور ڈاک بیج |
| 03 • خاموش بادل | جھیل، جنگل، اونچی وادی۔ موسم نمائش کا آخری خاکہ گم ہے۔ | تین تصویروں کو سایوں سے ترتیب دیں، ماڈل گلائیڈر کے دو نمونے مقابل کریں، مدد کے ساتھ پانچ روشن حلقوں پر تصویریں لیں۔ | تصویری نمائش مکمل، گلائیڈر اور فوٹو موڈ |
| 04 • فضائی میلہ | وادی، بندرگاہ، مشترکہ میدان۔ تین ٹیموں کے بورڈ بدل گئے۔ | تینوں پرانی مہریں ملائیں، بجٹ ۱۰۰ میں ۴۰ اور ۶۰ کے اسٹال لیں، تینوں جہازوں کے مجازی مظاہرے مکمل کریں۔ | مشترکہ پرواز کی تصویر، ٹیم کے نام، کہانی کا آخری البم اور آزاد کھیل |

ہر منزل پر خودکار محفوظ مقام اور مفت واپسی ہو۔ وصولی، انتخاب، اشارہ اور رسائی کی وہی پالیسی رہے۔ مہم کے بغیر بھی پچھلی پوری گیم چلے۔

## 18 | شناخت، اسٹور اور تکمیل کی جانچ

**آئیکن کا خاکہ** — گہرا نیلا پس منظر، گرم سنہری پر اور درمیان میں سفید جہاز۔ چھوٹے سائز پر تحریر کے بغیر پہچان آئے۔ فیچر گرافک میں دائیں بچے، بائیں ہینگر، درمیان میں پرواز کا خم اور واضح SKYCRAFT۔ اردو تعارفی سطر «ڈائری کا راز تلاش کریں، اپنا جہاز مکمل کریں اور وادی کے اوپر اڑیں۔»

**اسٹور کی مجوزہ ترتیب** — اصل قابلِ کھیل ورژن سے ڈائری، نقشہ، فیکٹری، ورکشاپ، معائنہ اور پرواز کی چھ تصویریں لی جائیں۔ 30 سیکنڈ کی ویڈیو میں پہلے 4 سیکنڈ آزاد پرواز، اگلے 6 سفر اور ڈائری، 6 پہیلی، 6 ورچوئل اسمبلی اور آخری 8 پرواز اور نام ہوں۔ اس وقت موجود تصویریں تصوراتی ہیں۔ ریلیز پر اس وقت کے Google Play قواعد، بچوں کی عمر کا انتخاب، معلومات کی تفصیل، لائسنس اور اصل ڈیوائس نتائج چیک کیے جائیں۔

**دائرۂ کار** — موجودہ مرحلہ صرف دستاویزات ہے۔ آئندہ سورس پُش کے لیے اوپر درج 2.2 کے اصول نافذ ہوں گے۔

<a name="ledger"></a>

## مرکزی رجسٹر • main

**مکمل 143 | ادھورے 0 | باقی 1 | کل نامکمل 1 | اگلا S080**

ہر قطار کا درجہ باقی، ادھورا یا مکمل ہوگا۔ مکمل کام کے ثبوت کے لیے اصل سورس کا راستہ اور main کی منفرد کمیٹ کلید لازم ہیں۔

| ID | حصہ | مطلوبہ سورس | درجہ | فائل | کمیٹ کلید | باقی ذیلی کام |
|---|---|---|---|---|---|---|
| S001 | بنیاد | سورس کی حدیں، فولڈرز اور آغاز کا مرکزی نقطہ | مکمل | Assets/Skycraft/Runtime/Core/SkySession.cs, Assets/Skycraft/Editor/AndroidIdentity.cs | SKY-S001-r01 | — |
| S002 | بنیاد | علاقوں، کرداروں اور اشیا کی مستقل شناخت | مکمل | Assets/Skycraft/Runtime/Core/Catalog.cs | SKY-S002-r01 | — |
| S003 | بنیاد | مقامی حالت اور ورژن کی منتقلی | مکمل | Assets/Skycraft/Runtime/Core/Progress.cs | SKY-S003-r02 | — |
| S004 | بنیاد | پروفائل، محفوظ نقل اور بحالی | مکمل | Assets/Skycraft/Runtime/Core/Profiles.cs | SKY-S004-r01 | — |
| S005 | زبان | پہلی زبان کی اسکرین اور محفوظ ترجیح | مکمل | Assets/Skycraft/Runtime/Core/SkySession.cs, Assets/Skycraft/Runtime/Language/LanguagePicker.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Interface/TravelMap.cs, Assets/Plugins/Android/SkyText.java | SKY-S005-r02 | — |
| S006 | زبان | متن کی کلیدیں، متبادل زبان اور اعداد | مکمل | Assets/Skycraft/Runtime/Language/LanguagePicker.cs, Assets/Skycraft/Runtime/Language/Strings.cs | SKY-S006-r01 | — |
| S007 | زبان | اردو، عربی، مخلوط سمت اور رسم الخط کی ترتیب | مکمل | Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Interface/TravelMap.cs, Assets/Skycraft/Runtime/Language/Captions.cs, Assets/Skycraft/Runtime/Language/LanguagePicker.cs, Assets/Skycraft/Runtime/Language/Typesetting.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/Exhibits.cs, Assets/Skycraft/Runtime/Story/Fit.cs, Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/Mystery.cs, Assets/Skycraft/Runtime/Story/Offers.cs, Assets/Skycraft/Runtime/Story/Store.cs, Assets/Skycraft/Runtime/Story/Wallet.cs, Assets/Skycraft/Runtime/World/Access.cs, Assets/Skycraft/Runtime/World/Activities.cs, Assets/Skycraft/Runtime/World/Album.cs, Assets/Skycraft/Runtime/World/Climate.cs, Assets/Skycraft/Runtime/World/Rides.cs, Assets/Skycraft/Runtime/World/Routes.cs, Assets/Skycraft/Runtime/World/Tickets.cs | SKY-S007-r02 | — |
| S008 | زبان | طویل متن، قابلِ توسیع بٹن اور سب ٹائٹل | مکمل | Assets/Skycraft/Runtime/Language/Captions.cs, Assets/Skycraft/Runtime/Language/Typesetting.cs, Assets/Skycraft/Runtime/World/Activities.cs | SKY-S008-r02 | — |
| S009 | بصری بنیاد | ریاضی سے سطحیں، قوسیں اور جالی | مکمل | Assets/Skycraft/Runtime/Art/Surfaces.cs | SKY-S009-r01 | — |
| S010 | بصری بنیاد | مشترکہ رنگ، سطحیں اور شیڈرز | مکمل | Assets/Skycraft/Runtime/Art/Paints.cs, Assets/Skycraft/Resources/SkySurface.shader | SKY-S010-r01 | — |
| S011 | بصری بنیاد | روشنی، سائے اور فاصلہ وار تفصیل | مکمل | Assets/Skycraft/Runtime/Art/ScenicForm.cs, Assets/Skycraft/Runtime/World/Follow.cs, Assets/Skycraft/Runtime/World/Landscape.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/World/Climate.cs, Assets/Skycraft/Resources/SkySurface.shader | SKY-S011-r02 | — |
| S012 | بصری بنیاد | کوڈ سے آئیکن، نشان، فریم اور نقشے کی لکیریں | مکمل | Assets/Skycraft/Runtime/Art/MapInk.cs, Assets/Skycraft/Runtime/Language/LanguagePicker.cs | SKY-S012-r01 | — |
| S013 | کردار | جسم، چہرہ، ہاتھ اور جوڑ | مکمل | Assets/Skycraft/Runtime/Actors/ActorRig.cs, Assets/Skycraft/Runtime/Actors/Acting.cs, Assets/Skycraft/Runtime/World/Rides.cs | SKY-S013-r02 | — |
| S014 | کردار | ایان اور زارا کے لباس و شناخت | مکمل | Assets/Skycraft/Runtime/Actors/Children.cs | SKY-S014-r02 | — |
| S015 | کردار | رحیم، مہر، بلال، حنا اور سمیر | مکمل | Assets/Skycraft/Runtime/Actors/Cast.cs | SKY-S015-r02 | — |
| S016 | کردار | چال، تاثرات، نظریں اور گفتگو کی حرکت | مکمل | Assets/Skycraft/Runtime/Actors/Acting.cs, Assets/Skycraft/Runtime/World/Residents.cs, Assets/Skycraft/Runtime/World/Album.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/Interface/Home.cs | SKY-S016-r02 | — |
| S017 | کنٹرول | مینو، آزاد سفر اور کہانی | مکمل | Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Interface/FrontPorch.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/Language/Typesetting.cs, Assets/Skycraft/Runtime/Core/SkySession.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs | SKY-S017-r02 | — |
| S018 | کنٹرول | پیدل حرکت، تصادم اور سیڑھیاں | مکمل | Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/Core/SkySession.cs, Assets/Skycraft/Runtime/Interface/Home.cs | SKY-S018-r01 | — |
| S019 | کنٹرول | کیمرہ، زوم، دیوار سے بچاؤ | مکمل | Assets/Skycraft/Runtime/World/Follow.cs, Assets/Skycraft/Runtime/World/Arrival.cs, Assets/Skycraft/Runtime/World/Access.cs | SKY-S019-r02 | — |
| S020 | کنٹرول | ایک ہاتھ، کم حرکت، سمت اور کنٹرول کی تبدیلی | مکمل | Assets/Skycraft/Runtime/World/Access.cs, Assets/Skycraft/Runtime/World/Footpath.cs, Assets/Skycraft/Runtime/Interface/TravelMap.cs | SKY-S020-r02 | — |
| S021 | دنیا | عالمی و مقامی نقشے اور نشان | مکمل | Assets/Skycraft/Runtime/Interface/LocalGuide.cs, Assets/Skycraft/Runtime/Interface/TravelMap.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Language/Typesetting.cs, Assets/Skycraft/Runtime/World/Tickets.cs | SKY-S021-r02 | — |
| S022 | دنیا | علاقہ لوڈ، پرانے علاقے کی صفائی اور واپسی | مکمل | Assets/Skycraft/Runtime/World/Passage.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Interface/LocalGuide.cs | SKY-S022-r02 | — |
| S023 | دنیا | قریبی کردار، روزمرہ معمول اور ہجوم | مکمل | Assets/Skycraft/Runtime/World/Residents.cs, Assets/Skycraft/Runtime/Story/Journal.cs | SKY-S023-r02 | — |
| S024 | دنیا | وقت، موسم اور مستقل مقامی تبدیلیاں | مکمل | Assets/Skycraft/Runtime/World/Festivals.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/World/Climate.cs, Assets/Skycraft/Runtime/World/Activities.cs | SKY-S024-r02 | — |
| S025 | W1–W2 | قراقرم، گاؤں، پل اور ورکشاپ | مکمل | Assets/Skycraft/Runtime/World/District1.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Interface/LocalGuide.cs | SKY-S025-r02 | — |
| S026 | W1–W2 | پتنگ اور پہاڑی تصویر کی سرگرمیاں | مکمل | Assets/Skycraft/Runtime/World/Activities.cs, Assets/Skycraft/Runtime/World/Observation.cs, Assets/Skycraft/Runtime/World/Follow.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/World/Album.cs | SKY-S026-r02 | — |
| S027 | W1–W2 | بازار، فیری، بندرگاہ اور گودام | مکمل | Assets/Skycraft/Runtime/World/District2.cs | SKY-S027-r02 | — |
| S028 | W1–W2 | گودی کے نشان اور گلی تلاش کرنا | مکمل | Assets/Skycraft/Runtime/World/Activities.cs, Assets/Skycraft/Runtime/Interface/Home.cs | SKY-S028-r02 | — |
| S029 | W3–W4 | وادی، کھیت، ٹرین اور اسٹیشن | مکمل | Assets/Skycraft/Runtime/World/District3.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/World/Rides.cs, Assets/Skycraft/Runtime/World/Passage.cs, Assets/Skycraft/Runtime/World/Album.cs, Assets/Skycraft/Runtime/World/Follow.cs | SKY-S029-r02 | — |
| S030 | W3–W4 | پل کا عکس اور ٹوکریوں کی ترسیل | مکمل | Assets/Skycraft/Runtime/World/Activities.cs, Assets/Skycraft/Runtime/World/ValleyGames.cs | SKY-S030-r02 | — |
| S031 | W3–W4 | صحرا، رصدگاہ اور بگی پارک | مکمل | Assets/Skycraft/Runtime/World/District4.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/World/Rides.cs, Assets/Skycraft/Runtime/World/Follow.cs, Assets/Skycraft/Runtime/Interface/LocalGuide.cs | SKY-S031-r02 | — |
| S032 | W3–W4 | جھنڈوں کی ریس اور ستاروں کی پہیلی | مکمل | Assets/Skycraft/Runtime/World/DesertGames.cs, Assets/Skycraft/Runtime/World/District4.cs, Assets/Skycraft/Runtime/World/Activities.cs, Assets/Skycraft/Runtime/World/Rides.cs | SKY-S032-r02 | — |
| S033 | W5–W6 | جھیل، جزیرے، کشتی گھر اور چٹانیں | مکمل | Assets/Skycraft/Runtime/World/District5.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/World/Festivals.cs, Assets/Skycraft/Runtime/Interface/LocalGuide.cs | SKY-S033-r02 | — |
| S034 | W5–W6 | قوس کی تصویر اور بوئیاں | مکمل | Assets/Skycraft/Runtime/World/Activities.cs, Assets/Skycraft/Runtime/World/Festivals.cs, Assets/Skycraft/Runtime/Interface/TravelMap.cs | SKY-S034-r02 | — |
| S035 | W5–W6 | برفانی ساحل، روشنی کا مینار اور شفق | مکمل | Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/World/District6.cs, Assets/Skycraft/Runtime/Interface/LocalGuide.cs | SKY-S035-r02 | — |
| S036 | W5–W6 | مینار کی تصویر اور برف کے عکس | مکمل | Assets/Skycraft/Runtime/World/Activities.cs | SKY-S036-r02 | — |
| S037 | سفر | سائیکل اور بگی کی شکل و حرکت | مکمل | Assets/Skycraft/Runtime/World/Rides.cs, Assets/Skycraft/Runtime/Actors/ActorRig.cs, Assets/Skycraft/Runtime/Actors/Acting.cs | SKY-S037-r02 | — |
| S038 | سفر | کشتی، فیری اور پانی پر حرکت | مکمل | Assets/Skycraft/Runtime/World/Rides.cs, Assets/Skycraft/Runtime/World/Follow.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Resources/GlassFloor.shader | SKY-S038-r02 | — |
| S039 | سفر | بس، ریل، وین، شٹل اور کرایے | مکمل | Assets/Skycraft/Runtime/World/Journey.cs, Assets/Skycraft/Runtime/World/Tickets.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Interface/FrontPorch.cs, Assets/Skycraft/Runtime/Story/Wallet.cs | SKY-S039-r02 | — |
| S040 | سفر | خرید، واپسی، گنجائش اور کارگو منتقلی | مکمل | Assets/Skycraft/Runtime/World/Tickets.cs | SKY-S040-r02 | — |
| S041 | آزاد کھیل | ایان یا زارا اور ساتھی کی تبدیلی | مکمل | Assets/Skycraft/Runtime/World/ClubMembers.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/World/Residents.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Story/Journal.cs | SKY-S041-r02 | — |
| S042 | آزاد کھیل | فوٹو موڈ اور منظر کے 12 محفوظ ریکارڈ | مکمل | Assets/Skycraft/Runtime/Actors/Portrait.cs, Assets/Skycraft/Runtime/Core/Progress.cs, Assets/Skycraft/Runtime/Language/LanguagePicker.cs, Assets/Skycraft/Runtime/World/Album.cs, Assets/Skycraft/Runtime/World/Arrival.cs, Assets/Skycraft/Runtime/World/Climate.cs, Assets/Skycraft/Runtime/World/ClubMembers.cs, Assets/Skycraft/Runtime/World/Festivals.cs, Assets/Skycraft/Runtime/World/Landscape.cs, Assets/Skycraft/Runtime/World/Passage.cs, Assets/Skycraft/Runtime/World/Residents.cs, Assets/Skycraft/Runtime/World/Walking.cs | SKY-S042-r02 | — |
| S043 | آزاد کھیل | اپنا راستہ، آئیکن اور مقامی بہترین وقت | مکمل | Assets/Skycraft/Runtime/World/Routes.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/Interface/TravelMap.cs, Assets/Skycraft/Runtime/World/Album.cs, Assets/Skycraft/Runtime/Core/Progress.cs | SKY-S043-r01 | — |
| S044 | آزاد کھیل | کلب کا جہاز، ظاہری تبدیلی اور مفت پرواز | مکمل | Assets/Skycraft/Runtime/World/Livery.cs, Assets/Skycraft/Runtime/World/Club.cs, Assets/Skycraft/Runtime/World/Rides.cs, Assets/Skycraft/Runtime/World/Follow.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/Core/Progress.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Language/LanguagePicker.cs | SKY-S044-r02 | — |
| S045 | کہانی | افتتاح، ڈائری اور تین نشان | مکمل | Assets/Skycraft/Runtime/Story/Opening.cs, Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/Core/Progress.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Interface/FrontPorch.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/World/Follow.cs, Assets/Skycraft/Runtime/World/Arrival.cs | SKY-S045-r02 | — |
| S046 | کہانی | پہلا معاہدہ، لفافہ اور رسید | مکمل | Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/Story/Contract.cs, Assets/Skycraft/Runtime/Story/Offers.cs, Assets/Skycraft/Runtime/Story/Fit.cs | SKY-S046-r02 | — |
| S047 | کہانی | مکالمے، اشارے، قبول، روکنا اور چھوڑنا | مکمل | Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/Story/Offers.cs, Assets/Skycraft/Runtime/Story/Contract.cs, Assets/Skycraft/Runtime/Core/Progress.cs | SKY-S047-r02 | — |
| S048 | کہانی | آٹھ سراغ، سمیر اور گم شدہ صفحہ | مکمل | Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/Story/Mystery.cs, Assets/Skycraft/Runtime/World/Climate.cs | SKY-S048-r02 | — |
| S049 | معیشت | بٹوہ اور منفرد رسید | مکمل | Assets/Skycraft/Runtime/Core/Progress.cs, Assets/Skycraft/Runtime/Story/Wallet.cs, Assets/Skycraft/Runtime/Story/Store.cs, Assets/Skycraft/Runtime/World/Tickets.cs, Assets/Skycraft/Runtime/World/Journey.cs, Assets/Skycraft/Runtime/World/Activities.cs, Assets/Skycraft/Runtime/World/Gates.cs | SKY-S049-r02 | — |
| S050 | معیشت | دکان، واؤچر، ذخیرہ اور ریک | مکمل | Assets/Skycraft/Runtime/Story/Store.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/Exhibits.cs, Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/Story/Contract.cs | SKY-S050-r02 | — |
| S051 | معیشت | مطالعہ، ترسیل، سائنس میلہ اور والٹ | مکمل | Assets/Skycraft/Runtime/Story/Offers.cs, Assets/Skycraft/Runtime/Story/Journal.cs | SKY-S051-r02 | — |
| S052 | معیشت | اعتماد، انعام، اسٹیکر اور مفت متبادل | مکمل | Assets/Skycraft/Runtime/Story/Wallet.cs, Assets/Skycraft/Runtime/Story/Store.cs, Assets/Skycraft/Runtime/Core/Profiles.cs, Assets/Skycraft/Runtime/Actors/Children.cs, Assets/Skycraft/Runtime/World/Activities.cs, Assets/Skycraft/Runtime/World/ClubMembers.cs, Assets/Skycraft/Runtime/World/Club.cs, Assets/Skycraft/Runtime/World/Livery.cs, Assets/Skycraft/Runtime/World/Tickets.cs | SKY-S052-r02 | — |
| S053 | صنعت | دھات، ہوا اور پہیوں کے مراکز | مکمل | Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/Store.cs, Assets/Skycraft/Runtime/Story/Exhibits.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/World/Residents.cs, Assets/Skycraft/Runtime/World/ClubMembers.cs | SKY-S053-r02 | — |
| S054 | صنعت | توانائی، سرکٹ اور آلات کی نمائش | مکمل | Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/SystemsExhibit.cs, Assets/Skycraft/Runtime/Story/Exhibits.cs, Assets/Skycraft/Runtime/Story/Store.cs | SKY-S054-r02 | — |
| S055 | صنعت | کیبن، شفاف مادے اور سپلائی کاؤنٹر | مکمل | Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/CabinExhibit.cs, Assets/Skycraft/Runtime/Story/Exhibits.cs | SKY-S055-r02 | — |
| S056 | صنعت | نمونے، موازنہ، مہر اور آرڈر | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/Exhibits.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/Store.cs | SKY-S056-r02 | — |
| S057 | ورکشاپ | ایک وقت میں ایک قابلِ گردش ماڈل | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/Store.cs | SKY-S057-r02 | — |
| S058 | ورکشاپ | مقام کا خاکہ، غلطی اور درست ملاپ | مکمل | Assets/Skycraft/Runtime/Story/Store.cs, Assets/Skycraft/Runtime/Story/Fit.cs | SKY-S058-r02 | — |
| S059 | ورکشاپ | نصب شکل، محفوظ حالت اور دونوں گنتیاں | مکمل | Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/Fit.cs, Assets/Skycraft/Runtime/Story/Store.cs, Assets/Skycraft/Runtime/Story/Journal.cs | SKY-S059-r02 | — |
| S060 | ورکشاپ | آٹھ دہرائیاں، ورچوئل معائنہ اور بیج | مکمل | Assets/Skycraft/Runtime/Story/Fit.cs, Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs | SKY-S060-r02 | — |
| S061 | پرواز | جہاز کا جسم، پر، دم، پہیے اور متحرک پروپیلر | مکمل | Assets/Skycraft/Runtime/World/Club.cs, Assets/Skycraft/Runtime/World/Livery.cs, Assets/Skycraft/Runtime/World/Follow.cs, Assets/Skycraft/Runtime/Story/Fit.cs | SKY-S061-r02 | — |
| S062 | پرواز | آرکیڈ حرکت، خودکار توازن اور کیمرے | مکمل | Assets/Skycraft/Runtime/World/Club.cs, Assets/Skycraft/Runtime/World/Rides.cs, Assets/Skycraft/Runtime/World/Follow.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/World/Climate.cs, Assets/Skycraft/Runtime/World/Gates.cs, Assets/Skycraft/Runtime/Story/Journal.cs | SKY-S062-r02 | — |
| S063 | پرواز | تین دائرے، مدد، بحالی اور واپسی | مکمل | Assets/Skycraft/Runtime/World/Club.cs, Assets/Skycraft/Runtime/World/Rides.cs, Assets/Skycraft/Runtime/World/Gates.cs, Assets/Skycraft/Runtime/World/Walking.cs | SKY-S063-r02 | — |
| S064 | پرواز | ٹیم، اختتامی البم، کریڈٹس اور دوبارہ پرواز | مکمل | Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/Story/Mystery.cs, Assets/Skycraft/Runtime/World/Club.cs, Assets/Skycraft/Runtime/World/Gates.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs | SKY-S064-r02 | — |
| S065 | تعلیم | ذاتی علم کی ڈائری اور اصطلاحات | مکمل | Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs | SKY-S065-r01 | — |
| S066 | تعلیم | تصویری موازنہ اور وجہ کی وضاحت | مکمل | Assets/Skycraft/Runtime/Story/StudyComparison.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs | SKY-S066-r01 | — |
| S067 | تعلیم | نئی مثال، مشق اور یاد دہانی | مکمل | Assets/Skycraft/Runtime/Story/StudyPractice.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/StudyComparison.cs | SKY-S067-r01 | — |
| S068 | تعلیم | لیول کا خلاصہ، باقی سبق اور آزاد مطالعہ | مکمل | Assets/Skycraft/Runtime/Story/StudySummary.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/Journal.cs | SKY-S068-r01 | — |
| S069 | آواز و رسائی | کوڈ سے ماحول اور حرکتی آوازیں | مکمل | Assets/Skycraft/Runtime/Sound/WorldSynth.cs, Assets/Skycraft/Runtime/Sound/Soundscape.cs, Assets/Skycraft/Runtime/Core/SkySession.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/World/Club.cs, Assets/Skycraft/Runtime/World/Journey.cs, Assets/Skycraft/Runtime/Story/Opening.cs, Assets/Skycraft/Runtime/Story/Mystery.cs | SKY-S069-r01 | — |
| S070 | آواز و رسائی | اشاروں کی آواز، بصری متبادل اور الگ کنٹرول | مکمل | Assets/Skycraft/Runtime/Sound/Signals.cs, Assets/Skycraft/Runtime/Sound/SoundControls.cs, Assets/Skycraft/Runtime/Sound/Soundscape.cs, Assets/Skycraft/Runtime/Sound/WorldSynth.cs, Assets/Skycraft/Runtime/Core/SkySession.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Language/LanguagePicker.cs, Assets/Skycraft/Runtime/Language/Typesetting.cs, Assets/Skycraft/Runtime/Story/Contract.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/Mystery.cs, Assets/Skycraft/Runtime/Story/Opening.cs, Assets/Skycraft/Runtime/World/Gates.cs, Assets/Skycraft/Runtime/World/Residents.cs, Assets/Skycraft/Runtime/World/Rides.cs, Assets/Skycraft/Runtime/World/Tickets.cs, Assets/Plugins/Android/SkyReader.java | SKY-S070-r01 | — |
| S071 | آواز و رسائی | رنگ کے ساتھ شکل، متن کا سائز اور تضاد | مکمل | Assets/Skycraft/Runtime/Interface/Reading.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Interface/TravelMap.cs, Assets/Skycraft/Runtime/Art/MapInk.cs, Assets/Skycraft/Runtime/Core/SkySession.cs, Assets/Skycraft/Runtime/Language/Captions.cs, Assets/Skycraft/Runtime/Language/LanguagePicker.cs, Assets/Skycraft/Runtime/Language/Typesetting.cs, Assets/Skycraft/Runtime/Story/Fit.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/World/Follow.cs, Assets/Skycraft/Runtime/World/Gates.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Resources/SkySurface.shader | SKY-S071-r01 | — |
| S072 | آواز و رسائی | توقف، واپس جانا اور رکا ہوا کام بحال کرنا | مکمل | Assets/Skycraft/Runtime/Interface/Pause.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Core/Profiles.cs, Assets/Skycraft/Runtime/Core/SkySession.cs, Assets/Skycraft/Runtime/Language/LanguagePicker.cs, Assets/Skycraft/Runtime/Sound/Soundscape.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/Fit.cs, Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/LessonBoard.cs, Assets/Skycraft/Runtime/Story/Opening.cs, Assets/Skycraft/Runtime/Story/StudyComparison.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/World/Album.cs, Assets/Skycraft/Runtime/World/Follow.cs, Assets/Skycraft/Runtime/World/Walking.cs | SKY-S072-r01 | — |
| S073 | موبائل | مقامی صلاحیت اور خودکار گرافکس | مکمل | Assets/Skycraft/Runtime/Core/DeviceProfile.cs, Assets/Skycraft/Runtime/Core/SkySession.cs, Assets/Skycraft/Runtime/Actors/ActorRig.cs, Assets/Skycraft/Runtime/Interface/FrontPorch.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Interface/Pause.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/Opening.cs, Assets/Skycraft/Runtime/World/Climate.cs, Assets/Skycraft/Runtime/World/Landscape.cs, Assets/Skycraft/Runtime/World/Residents.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Plugins/Android/SkyDevice.java | SKY-S073-r01 | — |
| S074 | موبائل | کم میموری، محدود ذخیرہ اور اشیا کا دوبارہ استعمال | مکمل | Assets/Skycraft/Runtime/Core/Memory.cs, Assets/Skycraft/Runtime/Core/DeviceProfile.cs, Assets/Skycraft/Runtime/Core/SkySession.cs, Assets/Skycraft/Runtime/Actors/ActorRig.cs, Assets/Skycraft/Runtime/Actors/RigResources.cs, Assets/Skycraft/Runtime/Art/ScenicForm.cs, Assets/Skycraft/Runtime/Interface/FrontPorch.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/World/Gates.cs, Assets/Skycraft/Runtime/World/Landscape.cs | SKY-S074-r01 | — |
| S075 | موبائل | حرارت اور فریم وقت کے مطابق منظر کی تبدیلی | مکمل | Assets/Skycraft/Runtime/Core/Pacing.cs, Assets/Skycraft/Runtime/Core/DeviceProfile.cs, Assets/Skycraft/Runtime/Core/Memory.cs, Assets/Skycraft/Runtime/Actors/Acting.cs, Assets/Skycraft/Runtime/Art/ScenicForm.cs, Assets/Skycraft/Runtime/Sound/Soundscape.cs, Assets/Skycraft/Runtime/World/Residents.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/Interface/Pause.cs, Assets/Plugins/Android/SkyDevice.java | SKY-S075-r01 | — |
| S076 | موبائل | ایپ پس منظر، کم جگہ اور محفوظ واپسی | مکمل | Assets/Skycraft/Runtime/Core/Lifecycle.cs, Assets/Skycraft/Runtime/Core/Profiles.cs, Assets/Skycraft/Runtime/Core/Progress.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Interface/Pause.cs, Assets/Skycraft/Runtime/Language/Strings.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/World/Follow.cs, Assets/Skycraft/Runtime/World/Tickets.cs, Assets/Skycraft/Runtime/World/Club.cs, Assets/Skycraft/Runtime/World/Gates.cs | SKY-S076-r01 | — |
| S077 | مکمل ربط | آغاز سے ہر علاقے تک براہ راست ربط | مکمل | Assets/Skycraft/Runtime/World/Tickets.cs, Assets/Skycraft/Runtime/Interface/TravelMap.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Interface/Pause.cs, Assets/Skycraft/Runtime/World/Passage.cs, Assets/Skycraft/Runtime/Interface/LocalGuide.cs | SKY-S077-r01 | — |
| S078 | مکمل ربط | کسی بھی ترتیب میں پہلے حاصل شدہ پرزوں کی مطابقت | مکمل | Assets/Skycraft/Runtime/Core/Progress.cs, Assets/Skycraft/Runtime/Story/Store.cs, Assets/Skycraft/Runtime/Story/Contract.cs | SKY-S078-r01 | — |
| S079 | مکمل ربط | آزاد سفر اور کہانی کے درمیان مشترک پیش رفت | مکمل | Assets/Skycraft/Runtime/Core/Progress.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Interface/Pause.cs, Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/World/Journey.cs, Assets/Skycraft/Runtime/Interface/TravelMap.cs, Assets/Skycraft/Runtime/World/Tickets.cs | SKY-S079-r01 | — |
| S080 | مکمل ربط | اختتام کے بعد مستقل دنیا، آف لائن مدد اور تمام مینو کا ربط | باقی | — | — | مکمل قطار |
| P-A01 | پرزہ | Body frame • A01 | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs | SKY-P-A01-r02 | — |
| P-A02 | پرزہ | Bulkhead set • A02 | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs | SKY-P-A02-r02 | — |
| P-A03 | پرزہ | Stringer/longitudinal member set • A03 | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs | SKY-P-A03-r02 | — |
| P-A04 | پرزہ | Fuselage exterior panels • A04 | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs | SKY-P-A04-r02 | — |
| P-A05 | پرزہ | Cabin floor structure • A05 | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/StudySummary.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs | SKY-P-A05-r02 | — |
| P-A06 | پرزہ | Door/window frame set • A06 | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs | SKY-P-A06-r02 | — |
| P-B01 | پرزہ | Left wing structural carrier • B01 | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs | SKY-P-B01-r02 | — |
| P-B02 | پرزہ | Right wing structural carrier • B02 | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs | SKY-P-B02-r02 | — |
| P-B03 | پرزہ | Spar set • B03 | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs | SKY-P-B03-r02 | — |
| P-B04 | پرزہ | Rib set • B04 | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs | SKY-P-B04-r02 | — |
| P-B05 | پرزہ | Wing exterior panel set • B05 | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs | SKY-P-B05-r02 | — |
| P-B06 | پرزہ | Wing strut set • B06 | مکمل | Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/VisitorGallery.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/Store.cs | SKY-P-B06-r02 | — |
| P-C01 | پرزہ | Horizontal stabilizer • C01 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/LessonBoard.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs | SKY-P-C01-r02 | — |
| P-C02 | پرزہ | Elevator • C02 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/TailLessons.cs | SKY-P-C02-r02 | — |
| P-C03 | پرزہ | Vertical stabilizer • C03 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/TailLessons.cs | SKY-P-C03-r02 | — |
| P-C04 | پرزہ | Rudder • C04 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/TailLessons.cs | SKY-P-C04-r02 | — |
| P-C05 | پرزہ | Aileron set • C05 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/TailLessons.cs | SKY-P-C05-r02 | — |
| P-C06 | پرزہ | Flap set • C06 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/TailLessons.cs | SKY-P-C06-r02 | — |
| P-D01 | پرزہ | Main landing gear leg set • D01 | مکمل | Assets/Skycraft/Runtime/Core/SkySession.cs, Assets/Skycraft/Runtime/World/Walking.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/Store.cs, Assets/Skycraft/Runtime/Story/Exhibits.cs, Assets/Skycraft/Runtime/Story/Fit.cs | SKY-P-D01-r01 | — |
| P-D02 | پرزہ | Nose gear unit • D02 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/WheelsLessons.cs | SKY-P-D02-r01 | — |
| P-D03 | پرزہ | Main wheel assemblies • D03 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/WheelsLessons.cs | SKY-P-D03-r01 | — |
| P-D04 | پرزہ | Nose wheel assembly • D04 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/WheelsLessons.cs | SKY-P-D04-r01 | — |
| P-D05 | پرزہ | Brake module • D05 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/WheelsLessons.cs | SKY-P-D05-r01 | — |
| P-D06 | پرزہ | Tire set • D06 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/WheelsLessons.cs | SKY-P-D06-r01 | — |
| P-E01 | پرزہ | Sealed piston engine unit • E01 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PowerLessons.cs | SKY-P-E01-r01 | — |
| P-E02 | پرزہ | Propeller unit • E02 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PowerLessons.cs | SKY-P-E02-r01 | — |
| P-E03 | پرزہ | Engine mount module • E03 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PowerLessons.cs | SKY-P-E03-r01 | — |
| P-E04 | پرزہ | Cowling module • E04 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PowerLessons.cs | SKY-P-E04-r01 | — |
| P-E05 | پرزہ | Cooling module • E05 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PowerLessons.cs | SKY-P-E05-r01 | — |
| P-E06 | پرزہ | Intake/exhaust educational module • E06 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PowerLessons.cs, Assets/Skycraft/Runtime/Story/SortingTable.cs | SKY-P-E06-r01 | — |
| P-F01 | پرزہ | Fuel tank set • F01 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/EnergyLessons.cs | SKY-P-F01-r01 | — |
| P-F02 | پرزہ | Fuel delivery module • F02 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/EnergyLessons.cs | SKY-P-F02-r01 | — |
| P-F03 | پرزہ | Ignition module • F03 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/EnergyLessons.cs | SKY-P-F03-r01 | — |
| P-F04 | پرزہ | Battery module • F04 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/EnergyLessons.cs | SKY-P-F04-r01 | — |
| P-F05 | پرزہ | Charging module • F05 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/EnergyLessons.cs, Assets/Skycraft/Runtime/Story/SystemsExhibit.cs | SKY-P-F05-r01 | — |
| P-F06 | پرزہ | Electrical distribution/wiring module • F06 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/EnergyLessons.cs | SKY-P-F06-r01 | — |
| P-G01 | پرزہ | Control stick/yoke • G01 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PanelLessons.cs | SKY-P-G01-r01 | — |
| P-G02 | پرزہ | Pedal set • G02 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PanelLessons.cs | SKY-P-G02-r01 | — |
| P-G03 | پرزہ | Flight-control linkage module • G03 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PanelLessons.cs | SKY-P-G03-r01 | — |
| P-G04 | پرزہ | Engine-control console • G04 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PanelLessons.cs | SKY-P-G04-r01 | — |
| P-G05 | پرزہ | Flight instrument panel • G05 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PanelLessons.cs | SKY-P-G05-r01 | — |
| P-G06 | پرزہ | Radio/navigation unit • G06 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/PanelLessons.cs | SKY-P-G06-r01 | — |
| P-H01 | پرزہ | Windshield/window set • H01 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/CabinLessons.cs, Assets/Skycraft/Runtime/Story/CabinExhibit.cs | SKY-P-H01-r01 | — |
| P-H02 | پرزہ | Seat set • H02 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/CabinLessons.cs | SKY-P-H02-r01 | — |
| P-H03 | پرزہ | Restraint set • H03 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/CabinLessons.cs | SKY-P-H03-r01 | — |
| P-H04 | پرزہ | Aircraft light set • H04 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/CabinLessons.cs | SKY-P-H04-r01 | — |
| P-H05 | پرزہ | Cabin ventilation module • H05 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/CabinLessons.cs | SKY-P-H05-r01 | — |
| P-H06 | پرزہ | Hardware and finishing kit • H06 | مکمل | Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/ModelView.cs, Assets/Skycraft/Runtime/Story/PartGallery.cs, Assets/Skycraft/Runtime/Story/DisplayCase.cs, Assets/Skycraft/Runtime/Story/CabinLessons.cs, Assets/Skycraft/Runtime/Story/Exhibits.cs, Assets/Skycraft/Runtime/Story/Fit.cs, Assets/Skycraft/Runtime/Story/Store.cs | SKY-P-H06-r01 | — |
| L01 | زبان | ur-PK اردو | مکمل | Assets/Skycraft/Runtime/Language/UrduParts.cs, Assets/Skycraft/Runtime/Core/Catalog.cs, Assets/Skycraft/Runtime/Story/Exhibits.cs, Assets/Skycraft/Runtime/Story/Fit.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Language/UrduStudy.cs, Assets/Skycraft/Runtime/Language/UrduLessons.cs, Assets/Skycraft/Runtime/Story/Store.cs, Assets/Skycraft/Runtime/Language/WorldLabels.cs, Assets/Skycraft/Runtime/Language/LanguagePicker.cs, Assets/Skycraft/Runtime/Language/Strings.cs, Assets/Skycraft/Runtime/Language/Typesetting.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Core/Pacing.cs, Assets/Plugins/Android/SkyText.java, Assets/Skycraft/Runtime/Story/Contract.cs, Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/Story/Mystery.cs, Assets/Skycraft/Runtime/Story/Opening.cs, Assets/Skycraft/Runtime/Story/Wallet.cs, Assets/Skycraft/Runtime/Interface/Home.cs, Assets/Skycraft/Runtime/Interface/LocalGuide.cs, Assets/Skycraft/Runtime/Interface/TravelMap.cs, Assets/Skycraft/Runtime/World/Activities.cs, Assets/Skycraft/Runtime/World/Climate.cs, Assets/Skycraft/Runtime/World/ClubMembers.cs, Assets/Skycraft/Runtime/World/Journey.cs, Assets/Skycraft/Runtime/World/Residents.cs, Assets/Skycraft/Runtime/World/Rides.cs, Assets/Skycraft/Runtime/World/Routes.cs, Assets/Skycraft/Runtime/World/Tickets.cs, Assets/Skycraft/Runtime/World/Walking.cs | SKY-L01-r04 | — |
| L02 | زبان | en English | مکمل | Assets/Skycraft/Runtime/Language/LanguagePicker.cs, Assets/Skycraft/Runtime/Language/Strings.cs, Assets/Skycraft/Runtime/Language/Typesetting.cs, Assets/Skycraft/Runtime/Story/Exhibits.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/SortingTable.cs, Assets/Skycraft/Runtime/World/Activities.cs | SKY-L02-r01 | — |
| L03 | زبان | ar العربية | مکمل | Assets/Skycraft/Runtime/Language/Packs/Arabic.cs, Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/Strings.cs, Assets/Skycraft/Runtime/Language/Typesetting.cs, Assets/Skycraft/Runtime/Language/UrduLessons.cs, Assets/Skycraft/Runtime/Language/UrduParts.cs, Assets/Skycraft/Runtime/Core/Catalog.cs, Assets/Skycraft/Runtime/Story/Journal.cs, Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs, Assets/Skycraft/Runtime/Story/Wallet.cs | SKY-L03-r01 | — |
| L04 | زبان | hi हिन्दी | مکمل | Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Language/Packs/Hindi.cs, Assets/Skycraft/Runtime/Language/Packs/Arabic.cs | SKY-L04-r01 | — |
| L05 | زبان | bn বাংলা | مکمل | Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Language/Packs/Bengali.cs | SKY-L05-r01 | — |
| L06 | زبان | zh-Hans 简体中文 | مکمل | Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Language/Packs/Chinese.cs | SKY-L06-r01 | — |
| L07 | زبان | es Español | مکمل | Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Language/Packs/Spanish.cs | SKY-L07-r01 | — |
| L08 | زبان | pt-BR Português (Brasil) | مکمل | Assets/Skycraft/Runtime/Language/Packs/PortugueseBrazil.cs, Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/NativeText.cs | SKY-L08-p14 | — |
| L09 | زبان | fr Français | مکمل | Assets/Skycraft/Runtime/Language/Packs/French.cs, Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Language/LanguagePicker.cs, Assets/Skycraft/Runtime/Language/Strings.cs | SKY-L09-r01 | 971 منفرد مشترکہ لغوی کلیدیں؛ 48/48 lessons؛ French pack/runtime/Android glyph اور UI/save fallback مربوط؛ source coverage audit مکمل، duplicate registrations ختم |
| L10 | زبان | de Deutsch | مکمل | Assets/Skycraft/Runtime/Language/Packs/German.cs, Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Language/LanguagePicker.cs, Assets/Skycraft/Runtime/Language/Strings.cs | SKY-L10-r01 | 971 منفرد مشترکہ لغوی کلیدیں؛ 48/48 lessons؛ German pack/runtime/Android glyph اور UI/save fallback مربوط؛ source coverage audit میں duplicate یا خالی ترجمہ نہیں، تمام lesson IDs اور entry point درست |
| L11 | زبان | ru Русский | مکمل | Assets/Skycraft/Runtime/Language/Packs/Russian.cs, Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Language/LanguagePicker.cs, Assets/Skycraft/Runtime/Language/Strings.cs | SKY-L11-r01 | 971 منفرد مشترکہ لغوی کلیدیں؛ 48/48 lessons؛ Russian pack/runtime mapping، Cyrillic/Ё Android glyph، language picker، UI/save fallback اور WorldLabels audit مکمل؛ کوئی duplicate/empty translation یا missing shared key نہیں |
| L12 | زبان | ja 日本語 | مکمل | Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Language/Packs/Japanese.cs | SKY-L12-r01 | — |
| L13 | زبان | ko 한국어 | مکمل | Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Language/Packs/Korean.cs | SKY-L13-r01 | — |
| L14 | زبان | id Bahasa Indonesia | مکمل | Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Language/Packs/Indonesian.cs | SKY-L14-r01 | — |
| L15 | زبان | tr Türkçe | مکمل | Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/NativeText.cs, Assets/Skycraft/Runtime/Language/Packs/Turkish.cs | SKY-L15-r01 | — |
| L16 | زبان | fa فارسی | مکمل | Assets/Skycraft/Runtime/Language/Translation.cs, Assets/Skycraft/Runtime/Language/Packs/Persian.cs | SKY-L16-r01 | — |

### سورس کی تبدیلیاں • فائلیں متعلقہ قطار میں درج ہیں

- S022 · `SKY-S022-r02` · مرحلہ وار لوڈ اور محفوظ واپسی · 24/144 (16.67%) · نامکمل 120 · اگلا S023 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S023 · `SKY-S023-r02` · قریبی کردار، روزمرہ معمول اور ہجوم · 25/144 (17.36%) · نامکمل 119 · اگلا S024 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S024 · `SKY-S024-r02` · وقت، موسم اور مستقل مقامی تبدیلیاں · 26/144 (18.06%) · نامکمل 118 · اگلا S025 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S025 · `SKY-S025-r02` · قراقرم، گاؤں، پل اور ورکشاپ · 27/144 (18.75%) · نامکمل 117 · اگلا S026 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S026 · `SKY-S026-r02` · پتنگ اور پہاڑی تصویر کی سرگرمیاں · 28/144 (19.44%) · نامکمل 116 · اگلا S027 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S027 · `SKY-S027-r02` · بازار، فیری، بندرگاہ اور گودام · 29/144 (20.14%) · نامکمل 115 · اگلا S028 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S028 · `SKY-S028-r02` · گودی کے نشان اور گلی تلاش کرنا · 30/144 (20.83%) · نامکمل 114 · اگلا S029 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S029 · `SKY-S029-r02` · وادی، کھیت، ٹرین اور اسٹیشن · 31/144 (21.53%) · نامکمل 113 · اگلا S030 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S030 · `SKY-S030-r02` · پل کا عکس اور ٹوکریوں کی ترسیل · 32/144 (22.22%) · نامکمل 112 · اگلا S031 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S031 · `SKY-S031-r02` · صحرا، رصدگاہ اور بگی پارک · 33/144 (22.92%) · نامکمل 111 · اگلا S032 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S032 · `SKY-S032-r02` · جھنڈوں کی ریس اور ستاروں کی پہیلی · 34/144 (23.61%) · نامکمل 110 · اگلا S033 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S033 · `SKY-S033-r02` · جھیل، جزیرے، کشتی گھر اور چٹانیں · 35/144 (24.31%) · نامکمل 109 · اگلا S034 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S034 · `SKY-S034-r02` · قوس کی تصویر اور بوئیاں · 36/144 (25.00%) · نامکمل 108 · اگلا S035 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S035 · `SKY-S035-r02` · برفانی ساحل، روشنی کا مینار اور شفق · 37/144 (25.69%) · نامکمل 107 · اگلا S036 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S036 · `SKY-S036-r02` · مینار کی تصویر اور برف کے عکس · 38/144 (26.39%) · نامکمل 106 · اگلا S037 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S037 · `SKY-S037-r02` · سائیکل اور بگی کی شکل و حرکت · 39/144 (27.08%) · نامکمل 105 · اگلا S038 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S038 · `SKY-S038-r02` · کشتی، فیری اور پانی پر حرکت · 40/144 (27.78%) · نامکمل 104 · اگلا S039 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S039 · `SKY-S039-r02` · بس، ریل، وین، شٹل اور کرایے · 41/144 (28.47%) · نامکمل 103 · اگلا S040 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S040 · `SKY-S040-r02` · خرید، واپسی، گنجائش اور کارگو منتقلی · 42/144 (29.17%) · نامکمل 102 · اگلا S041 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S041 · `SKY-S041-r02` · ایان یا زارا اور ساتھی کی تبدیلی · 43/144 (29.86%) · نامکمل 101 · اگلا S042 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S042 · `SKY-S042-r02` · فوٹو موڈ اور منظر کے 12 محفوظ ریکارڈ · 44/144 (30.56%) · نامکمل 100 · اگلا S044 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S044 · `SKY-S044-r02` · کلب کا جہاز، ظاہری تبدیلی اور مفت پرواز · 45/144 (31.25%) · نامکمل 99 · اگلا S045 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S045 · `SKY-S045-r02` · افتتاح، ڈائری اور تین نشان · 46/144 (31.94%) · نامکمل 98 · اگلا S046 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S046 · `SKY-S046-r02` · پہلا معاہدہ، لفافہ اور رسید · 47/144 (32.64%) · نامکمل 97 · اگلا S047 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S047 · `SKY-S047-r02` · پیشکش کا جائزہ، مشکل کے مطابق اشارے، محفوظ مرحلہ، راستہ بدلنا اور مفت واپسی · 48/144 (33.33%) · نامکمل 96 · اگلا S048 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S048 · `SKY-S048-r02` · آٹھ سراغ، بندرگاہ کی بارش، رسید اور صندوق کا ملاپ، سمیر کا بیان، وادی، ٹیم کے دستخط اور مفت واپسی · 49/144 (34.03%) · نامکمل 95 · اگلا S049 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S049 · `SKY-S049-r02` · منفرد رسید، پہلے اور بعد کی رقم، سرگرمیوں کا الگ حساب، پہلی پرواز کا فوری انعام اور پرانے بٹوے کی رقم برقرار · 50/144 (34.72%) · نامکمل 94 · اگلا S050 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S050 · `SKY-S050-r02` · نمونہ پہچان کر مفت واؤچر، فیس اور گنجائش کا جائزہ، آرڈر کی تصدیق، سامان اور ریک کی رسید · 51/144 (35.42%) · نامکمل 93 · اگلا S051 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S051 · `SKY-S051-r02` · مطالعے کے تین مرحلے، دو رسیدوں کی ترسیل، عکس اور ترتیب کے مقابلے، محفوظ پیش رفت، ایک بار ادائیگی اور مشکل اختیاری مشق · 52/144 (36.11%) · نامکمل 92 · اگلا S052 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S052 · `SKY-S052-r02` · بارہ علاقائی اسٹیکر، اعتماد کے ستارے، نیلا جہاز، یادگاری اسکارف اور ریک پر ہر مکمل گروپ کے لیے ایک بار خودکار انعام · 53/144 (36.81%) · نامکمل 91 · اگلا S053 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S053 · `SKY-S053-r02` · دھات، ہوا، بالکونی اور پہیوں کی مقامی متحرک نمائش، دستی مناظر، معائنہ اور B06 کا دھات گھر سے ربط · 54/144 (37.50%) · نامکمل 90 · اگلا S054 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S054 · `SKY-S054-r02` · توانائی اور حرارت کا بند ماڈل، ٹوکن اور روشنی کا سینسر، سمت کا پیغام، معائنہ اور H04 کا سرکٹ مرکز سے ربط · 55/144 (38.19%) · نامکمل 89 · اگلا S055 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S055 · `SKY-S055-r02` · شفاف کھڑکی، نشست، حفاظتی پٹے، ہوا کی جالی اور سپلائی کاؤنٹر کی متحرک نمائش اور انفرادی معائنہ · 56/144 (38.89%) · نامکمل 88 · اگلا S056 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S056 · `SKY-S056-r02` · دو مفت نمونوں کا موازنہ، کارڈ پر درست انتخاب، اختیاری نمائش، مہر اور اسی نمونے سے آرڈر کا واؤچر · 57/144 (39.58%) · نامکمل 87 · اگلا S057 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S057 · `SKY-S057-r02` · تمام 48 پرزوں کے لیے ایک مشترکہ سہ جہتی نمائش، انگلی اور تیروں سے گردش اور نصب پرزے کا جہاز پر علامتی منظر · 58/144 (40.28%) · نامکمل 86 · اگلا S058 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S058 · `SKY-S058-r02` · جہاز کے خاکے پر آٹھ قابل انتخاب نشان، غلطی پر زارا کی وضاحت، دوبارہ کوشش اور درست ملاپ پر نصب منظر · 59/144 (40.97%) · نامکمل 85 · اگلا S059 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S059 · `SKY-S059-r02` · محفوظ شناخت سے نصب شکل کی بحالی، اسی جہاز پر پہلے اور بعد کا موازنہ، ریک پر درست خانہ اور موصول و نصب کی الگ گنتیاں · 60/144 (41.67%) · نامکمل 84 · اگلا S060 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S060 · `SKY-S060-r02` · آٹھ گروپوں کے پہلے کارڈ کی دہرائی، نامکمل قطار سے متعلقہ کام کا راستہ، لفٹ کے غلط لیبل کی اصلاح اور رحیم کا ورچوئل بیج · 61/144 (42.36%) · نامکمل 83 · اگلا S061 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S061 · `SKY-S061-r02` · کلب اور ذاتی جہاز کے بلند پر، سہارے، تین پہیے، متحرک پروپیلر، ایلرون، ایلیویٹر اور رڈر، رنگ اور کاک پٹ کے منظر کی مطابقت · 62/144 (43.06%) · نامکمل 82 · اگلا S062 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S062 · `SKY-S062-r02` · صبح ہینگر سے خودکار روانگی، دو محوری پیڈ، بلندی کی مدد، اندرونی اور بیرونی کیمرے اور ماہر کے لیے اختیاری ۳۰ سیکنڈ کا تمغہ · 63/144 (43.75%) · نامکمل 81 · اگلا S063 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S063 · `SKY-S063-r02` · پل، جھیل اور ورکشاپ کے دائروں سے ترتیب وار گزرنا، سمت کا نشان، دو غلطیوں پر رہنمائی، آخری مقام سے بحالی اور خودکار واپسی · 64/144 (44.44%) · نامکمل 80 · اگلا S064 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S064 · `SKY-S064-r02` · وادی کی پرانی اور نئی تصویر، جزیرے کا خاکہ، ٹیم، محفوظ انعام، سفر اور اشارے کا نتیجہ، دوبارہ پرواز اور ذاتی جہاز میں آزاد سفر · 65/144 (45.14%) · نامکمل 79 · اگلا S065 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S065 · `SKY-S065-r01` · مشن کے بغیر ۴۸ پرزوں کے مطالعے، متحرک نمائش، عام غلط فہمی، روزمرہ مثال، ۱۶ اصطلاحات اور الگ ذاتی نشان · 66/144 (45.83%) · نامکمل 78 · اگلا S066 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S066 · `SKY-S066-r01` · آٹھ گروپوں اور ترسیل کے بجٹ کے تصویری موازنے، دو سطحوں پر کھلونے کی حرکت، دستی مناظر اور وجہ کی وضاحت · 67/144 (46.53%) · نامکمل 77 · اگلا S067 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S067 · `SKY-S067-r01` · نئی مثال، پیش گوئی اور وجہ کی مشق، مدد اور ذاتی یاد دہانی · 68/144 (47.22%) · نامکمل 76 · اگلا S068 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S068 · `SKY-S068-r01` · ڈائری اور البم میں آٹھ موضوعات کا خلاصہ، مطالعے اور مشق کے الگ درجے، باقی سبق، آزاد مطالعہ اور نمائش پر واپسی · 69/144 (47.92%) · نامکمل 75 · اگلا P-A01 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-A01 · `SKY-P-A01-r02` · دھات گھر میں ڈھانچے اور آرائش کی پہیلی، وزن کی حرکت، ہلکا ماڈل اور جہاز پر نصب حلقے · 70/144 (48.61%) · نامکمل 74 · اگلا P-A02 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-A02 · `SKY-P-A02-r02` · گول خاکے سے درست سیکشن کا ملاپ، دھات گھر اور ڈائری میں حرکتی مثال، وضاحت اور جہاز پر تین عرضی حصے · 71/144 (49.31%) · نامکمل 73 · اگلا P-A03 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-A03 · `SKY-P-A03-r02` · لمبی اور چھوٹی پٹیوں کی ترتیب کی پہیلی، دھات گھر اور ڈائری میں حرکتی مثال، وضاحت اور جہاز کے دونوں طرف نصب پٹیاں · 72/144 (50.00%) · نامکمل 72 · اگلا P-A04 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-A04 · `SKY-P-A04-r02` · مواد کی تجربہ گاہ میں برابر حجم کے ایلومینیم اور فولاد کا متحرک ترازو، تہہ دار نمونہ، پہیلی اور جہاز پر نصب خم دار بیرونی پینل · 73/144 (50.69%) · نامکمل 71 · اگلا P-A05 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-A05 · `SKY-P-A05-r02` · ورکشاپ گودام میں ۳، ۲، ۱ کی برابر تقسیم، دونوں درست ترتیبوں کی قبولیت، مدد، حرکتی مثال اور کھلے کیبن میں نصب فرش · 74/144 (51.39%) · نامکمل 70 · اگلا P-A06 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-A06 · `SKY-P-A06-r02` · مستطیل دروازے کے خاکے سے فریم کا ملاپ، دھات گھر اور ڈائری میں حرکتی مثال، وضاحت اور جہاز پر دروازے اور کھڑکی کے الگ فریم · 75/144 (52.08%) · نامکمل 69 · اگلا P-B01 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-B01 · `SKY-P-B01-r02` · پائلٹ کے رخ سے بائیں پر کی شناخت، گھومتا خاکہ، عکس کی پہیلی اور جہاز پر نصب بایاں ڈھانچہ · 76/144 (52.78%) · نامکمل 68 · اگلا P-B02 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-B02 · `SKY-P-B02-r02` · دائیں پر کی عکس نما پٹیوں کی پہیلی، ہوا گھر اور ڈائری میں متحرک موازنہ اور پائلٹ کی دائیں جانب نصب ڈھانچہ · 77/144 (53.47%) · نامکمل 67 · اگلا P-B03 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-B03 · `SKY-P-B03-r02` · پر کے لمبے سہارے کی شناخت، حرکت کرتے تیر سے اسپار اور پسلیوں کا فرق، پہیلی اور جہاز پر نصب دو اسپار · 78/144 (54.17%) · نامکمل 66 · اگلا P-B04 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-B04 · `SKY-P-B04-r02` · تین پسلیوں کے خاکوں کو چھوٹے سے بڑے کی ترتیب میں چننے کی پہیلی، متحرک پیمائش اور پر پر نصب خم دار پسلیاں · 79/144 (54.86%) · نامکمل 65 · اگلا P-B05 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-B05 · `SKY-P-B05-r02` · ہموار سطح کے خاکے سے کارڈ کا ملاپ، حرکتی مثال اور پر پر نصب خم دار پینل · 80/144 (55.56%) · نامکمل 64 · اگلا P-B06 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-B06 · `SKY-P-B06-r02` · شمالی دھات گھر میں ترچھے سہاروں کے نشان کی پہیلی، متحرک خاکہ اور طیارے کے دونوں پروں کے سہاروں کا نصب منظر · 81/144 (56.25%) · نامکمل 63 · اگلا P-C01 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-C01 · `SKY-P-C01-r02` · Horizontal stabilizer • C01 · 82/144 (56.94%) · نامکمل 62 · اگلا P-C02 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-C02 · `SKY-P-C02-r02` · Elevator • C02 · 83/144 (57.64%) · نامکمل 61 · اگلا P-C03 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-C03 · `SKY-P-C03-r02` · Vertical stabilizer • C03 · 84/144 (58.33%) · نامکمل 60 · اگلا P-C04 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-C04 · `SKY-P-C04-r02` · Rudder • C04 · 85/144 (59.03%) · نامکمل 59 · اگلا P-C05 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-C05 · `SKY-P-C05-r02` · Aileron set • C05 · 86/144 (59.72%) · نامکمل 58 · اگلا P-C06 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-C06 · `SKY-P-C06-r02` · Flap set • C06 · 87/144 (60.42%) · نامکمل 57 · اگلا P-D02 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-D02 · `SKY-P-D02-r01` · Nose gear unit • D02 · 88/144 (61.11%) · نامکمل 56 · اگلا P-D03 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-D03 · `SKY-P-D03-r01` · Main wheel assemblies • D03 · 89/144 (61.81%) · نامکمل 55 · اگلا P-D04 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-D04 · `SKY-P-D04-r01` · Nose wheel assembly • D04 · 90/144 (62.50%) · نامکمل 54 · اگلا P-D05 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-D05 · `SKY-P-D05-r01` · Brake module • D05 · 91/144 (63.19%) · نامکمل 53 · اگلا P-D06 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-D06 · `SKY-P-D06-r01` · Tire set • D06 · 92/144 (63.89%) · نامکمل 52 · اگلا P-E01 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-E01 · `SKY-P-E01-r01` · Sealed piston engine unit • E01 · 93/144 (64.58%) · نامکمل 51 · اگلا P-E02 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-E02 · `SKY-P-E02-r01` · Propeller unit • E02 · 94/144 (65.28%) · نامکمل 50 · اگلا P-E03 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-E03 · `SKY-P-E03-r01` · Engine mount module • E03 · 95/144 (65.97%) · نامکمل 49 · اگلا P-E04 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-E04 · `SKY-P-E04-r01` · Cowling module • E04 · 96/144 (66.67%) · نامکمل 48 · اگلا P-E05 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-E05 · `SKY-P-E05-r01` · Cooling module • E05 · 97/144 (67.36%) · نامکمل 47 · اگلا P-E06 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-E06 · `SKY-P-E06-r01` · Intake/exhaust educational module • E06 · 98/144 (68.06%) · نامکمل 46 · اگلا P-F01 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-F01 · `SKY-P-F01-r01` · Fuel tank set • F01 · 99/144 (68.75%) · نامکمل 45 · اگلا P-F02 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-F02 · `SKY-P-F02-r01` · Fuel delivery module • F02 · 100/144 (69.44%) · نامکمل 44 · اگلا P-F03 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-F03 · `SKY-P-F03-r01` · Ignition module • F03 · 101/144 (70.14%) · نامکمل 43 · اگلا P-F04 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-F04 · `SKY-P-F04-r01` · Battery module • F04 · 102/144 (70.83%) · نامکمل 42 · اگلا P-F05 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-F05 · `SKY-P-F05-r01` · Charging module • F05 · 103/144 (71.53%) · نامکمل 41 · اگلا P-F06 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-F06 · `SKY-P-F06-r01` · Electrical distribution/wiring module • F06 · 104/144 (72.22%) · نامکمل 40 · اگلا P-G01 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-G01 · `SKY-P-G01-r01` · Control stick/yoke • G01 · 105/144 (72.92%) · نامکمل 39 · اگلا P-G02 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-G02 · `SKY-P-G02-r01` · Pedal set • G02 · 106/144 (73.61%) · نامکمل 38 · اگلا P-G03 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-G03 · `SKY-P-G03-r01` · Flight-control linkage module • G03 · 107/144 (74.31%) · نامکمل 37 · اگلا P-G04 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-G04 · `SKY-P-G04-r01` · Engine-control console • G04 · 108/144 (75.00%) · نامکمل 36 · اگلا P-G05 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-G05 · `SKY-P-G05-r01` · Flight instrument panel • G05 · 109/144 (75.69%) · نامکمل 35 · اگلا P-G06 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-G06 · `SKY-P-G06-r01` · Radio/navigation unit • G06 · 110/144 (76.39%) · نامکمل 34 · اگلا P-H01 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-H01 · `SKY-P-H01-r01` · Windshield/window set • H01 · 111/144 (77.08%) · نامکمل 33 · اگلا P-H02 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-H02 · `SKY-P-H02-r01` · Seat set • H02 · 112/144 (77.78%) · نامکمل 32 · اگلا P-H03 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-H03 · `SKY-P-H03-r01` · Restraint set • H03 · 113/144 (78.47%) · نامکمل 31 · اگلا P-H04 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-H04 · `SKY-P-H04-r01` · Aircraft light set • H04 · 114/144 (79.17%) · نامکمل 30 · اگلا P-H05 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-H05 · `SKY-P-H05-r01` · Cabin ventilation module • H05 · 115/144 (79.86%) · نامکمل 29 · اگلا P-H06 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- P-H06 · `SKY-P-H06-r01` · Hardware and finishing kit • H06 · 116/144 (80.56%) · نامکمل 28 · اگلا S069 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S069 · `SKY-S069-r01` · کوڈ سے ماحول اور حرکتی آوازیں · 117/144 (81.25%) · نامکمل 27 · اگلا S070 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S070 · `SKY-S070-r01` · اشاروں کی آواز، بصری متبادل اور الگ کنٹرول · 118/144 (81.94%) · نامکمل 26 · اگلا S071 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S071 · `SKY-S071-r01` · رنگ کے ساتھ شکل، متن کا سائز اور تضاد · 119/144 (82.64%) · نامکمل 25 · اگلا S072 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S072 · `SKY-S072-r01` · توقف، واپس جانا اور رکا ہوا کام بحال کرنا · 120/144 (83.33%) · نامکمل 24 · اگلا S073 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S073 · `SKY-S073-r01` · مقامی صلاحیت اور خودکار گرافکس · 121/144 (84.03%) · نامکمل 23 · اگلا S074 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S074 · `SKY-S074-r01` · کم میموری، محدود ذخیرہ اور اشیا کا دوبارہ استعمال · 122/144 (84.72%) · نامکمل 22 · اگلا S075 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S075 · `SKY-S075-r01` · حرارت اور فریم وقت کے مطابق منظر کی تبدیلی · 123/144 (85.42%) · نامکمل 21 · اگلا S076 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S076 · `SKY-S076-r01` · ایپ پس منظر، کم جگہ اور محفوظ واپسی · 124/144 (86.11%) · نامکمل 20 · اگلا L01 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L01 · `SKY-L01-r01` · 48 پرزوں کے اردو نام اور کام، آٹھ حصے، نمونے، خواص، نمائشیں اور سبق کے مقامات۔ قطار ابھی ادھوری ہے۔ 124/144 (86.11%) · نامکمل 20 · اگلا L01 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L01 · `SKY-L01-r02` · ڈائری میں 48 پرزوں کی وضاحتیں، روزمرہ مثالیں اور 16 فنی اصطلاحات اردو میں۔ `Assets/Skycraft/Runtime/Language/UrduStudy.cs` اور `Assets/Skycraft/Runtime/Story/KnowledgeJournal.cs`۔ قطار ادھوری ہے۔ 124/144 (86.11%) · نامکمل 20 · اگلا L01 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L01 · `SKY-L01-r03` · A01 تا D06 کے 24 اسباق کے سوال، جوابات، وجوہات اور اشارے اردو میں۔ Assets/Skycraft/Runtime/Language/UrduLessons.cs, Assets/Skycraft/Runtime/Story/LearningCards.cs, Assets/Skycraft/Runtime/Story/Store.cs · قطار ادھوری ہے۔ 124/144 (86.11%) · نامکمل 20 · اگلا L01 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L01 · `SKY-L01-r04` · ur-PK اردو · 125/144 (86.81%) · نامکمل 19 · اگلا L02 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L02 · `SKY-L02-r01` · en English · 126/144 (87.50%) · نامکمل 18 · اگلا L03 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L03 · `SKY-L03-r01` · ar العربية · 127/144 (88.19%) · نامکمل 17 · اگلا L04 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L04 · `SKY-L04-r01` · hi हिन्दी · 128/144 (88.89%) · نامکمل 16 · اگلا L05 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L05 · `SKY-L05-r01` · bn বাংলা · 129/144 (89.58%) · نامکمل 15 · اگلا L06 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L06 · `SKY-L06-r01` · zh-Hans 简体中文 · 130/144 (90.28%) · نامکمل 14 · اگلا L07 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L07 · `SKY-L07-r01` · ہسپانوی مینو، مکالمے، نقشے، سرگرمیاں، کنٹرول، پیغامات، ڈائری اور 48 پرزوں کے اسباق · 131/144 (90.97%) · نامکمل 13 · اگلا L08 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L08 · `SKY-L08-p14` · pt-BR: 971 منفرد لغوی کلیدیں (ہسپانوی حوالہ پیک کی تمام 969 کلیدیں اور دو اضافی Strings fallback لیبل)، 48/48 اسباق، 48/48 پرزوں کے نام، 6/6 خطے، 48/48 عالمی لیبل، 8/8 سائٹس، 8/8 مظاہرے، 48/48 افعال، 8/8 زونز، 16/16 مواد اور 16/16 خصوصیات؛ مینو، مکالمہ، نقشہ، کنٹرول، محفوظ پیش رفت اور Android رسم الخط کے راستوں کا سورس جائزہ · 132/144 (91.67%) · نامکمل 12 · اگلا L09 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L09 · `SKY-L09-p01` · fr Français: 80/969 بنیادی پرزوں اور ان کے افعال کی لغوی کلیدیں شامل؛ پیک ابھی رجسٹر نہیں، باقی 889 کلیدیں، 48 اسباق اور مکمل locale integration باقی · 132/144 (91.67%) · نامکمل 12 · اگلا L09 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L09 · `SKY-L09-p02` · fr Français: اگلے 80 ترجمے شامل؛ 160/969 لغوی کلیدیں مکمل، باقی 809 کلیدیں، 48 اسباق اور locale integration باقی · 132/144 (91.67%) · نامکمل 12 · اگلا L09 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L09 · `SKY-L09-p03` · fr Français: مزید 80 اصطلاحات، تعلیمی تعریفیں اور فیکٹری لیبل شامل؛ 240/969 لغوی کلیدیں مکمل، باقی 729 کلیدیں، 48 اسباق اور locale integration باقی · 132/144 (91.67%) · نامکمل 12 · اگلا L09 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L09 · `SKY-L09-p04` · fr Français: نظامی پیغامات، خطے، کردار، سواری، نقشے، وقت اور گرافکس کی سیٹنگز کے 80 مزید ترجمے؛ 320/969 حوالہ کلیدیں اور دو fallback لیبل، باقی 649 حوالہ کلیدیں، 48 اسباق اور locale integration باقی · 132/144 (91.67%) · نامکمل 12 · اگلا L09 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L09 · `SKY-L09-p05` · fr Français: گرافکس/کارکردگی، محفوظ پیش رفت، آواز/رسائی، سبق کے اشارے اور فیکٹری مکالموں کے مزید ترجمے؛ 400/969 حوالہ کلیدیں اور دو fallback لیبل، باقی 569 حوالہ کلیدیں، 48 اسباق اور locale integration باقی · 132/144 (91.67%) · نامکمل 12 · اگلا L09 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L09 · `SKY-L09-p06` · fr Français: ڈائری، معائنہ، پرزوں کی شناخت، انعامات اور پہلے پرواز کے خلاصے کے مزید ترجمے؛ 480/969 حوالہ کلیدیں اور دو fallback لیبل، باقی 489 حوالہ کلیدیں، 48 اسباق اور locale integration باقی · 132/144 (91.67%) · نامکمل 12 · اگلا L09 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L09 · `SKY-L09-p07` · fr Français: مطالعہ/مشق UI، بصری پہیلی لیبل اور بندرگاہی کہانی کے مکالمے شامل؛ 560/969 حوالہ کلیدیں اور دو fallback لیبل، باقی 409 حوالہ کلیدیں، 48 اسباق اور locale integration باقی · 132/144 (91.67%) · نامکمل 12 · اگلا L09 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L09 · `SKY-L09-p08` · fr Français: مشن/آفر UI، ترسیل و بجٹ کی مشقیں، ابتدائی کہانی اور کارگو/پرزہ اسٹور کے مزید ترجمے؛ 640/969 حوالہ کلیدیں اور دو fallback لیبل، باقی 329 حوالہ کلیدیں، 48 اسباق اور locale integration باقی · 132/144 (91.67%) · نامکمل 12 · اگلا L09 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L09 · `SKY-L09-p09` · fr Français: سائنس کی مشقیں، طبیعیات/سمت/روشنی/بجٹ کے وضاحتی متن اور مطالعہ فیڈبیک شامل؛ 720/969 حوالہ کلیدیں اور دو fallback لیبل، باقی 249 حوالہ کلیدیں، 48 اسباق اور locale integration باقی · 132/144 (91.67%) · نامکمل 12 · اگلا L09 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L09 · `SKY-L09-p10` · fr Français: مطالعہ خلاصہ، نمائش کی ہدایات، معائنہ سوالات اور تعلیمی جوابات شامل؛ 800/969 حوالہ کلیدیں اور دو fallback لیبل، باقی 169 حوالہ کلیدیں، 48 اسباق اور locale integration باقی · 132/144 (91.67%) · نامکمل 12 · اگلا L09 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L12 · `SKY-L12-r01` · جاپانی مینو، مکالمے، نقشے، سرگرمیاں، کنٹرول، پیغامات، ڈائری اور 48 پرزوں کے اسباق · 136/144 (94.44%) · نامکمل 8 · اگلا L13 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L13 · `SKY-L13-r01` · کوریائی مینو، مکالمے، نقشے، سرگرمیاں، کنٹرول، پیغامات، ڈائری اور 48 پرزوں کے اسباق · 137/144 (95.14%) · نامکمل 7 · اگلا L14 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L14 · `SKY-L14-r01` · انڈونیشیائی مینو، مکالمے، نقشے، سرگرمیاں، کنٹرول، پیغامات، ڈائری اور 48 پرزوں کے اسباق · 138/144 (95.83%) · نامکمل 6 · اگلا L15 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L15 · `SKY-L15-r01` · ترکی مینو، مکالمے، نقشے، سرگرمیاں، کنٹرول، پیغامات، ڈائری اور 48 پرزوں کے اسباق · 139/144 (96.53%) · نامکمل 5 · اگلا L16 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- L16 · `SKY-L16-r01` · فارسی مینو، مکالمے، نقشے، سرگرمیاں، کنٹرول، پیغامات، ڈائری اور 48 پرزوں کے اسباق · 140/144 (97.22%) · نامکمل 4 · اگلا S077 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S077 · `SKY-S077-r01` · پہلی بار نقشے یا فہرست سے چھوں علاقوں میں بلا کرایہ براہ راست داخلہ، بعد کے سفر کی تصدیق اور نقشے پر محفوظ واپسی · 141/144 (97.92%) · نامکمل 3 · اگلا S078 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S078 · `SKY-S078-r01` · کسی بھی ترتیب کی رسید، ریک، سامان اور نصب حالت محفوظ، گم شدہ ادا شدہ آرڈر کی بلا کٹوتی وصولی، پہلے سے نصب A01 کے بعد اگلا پرزہ · 142/144 (98.61%) · نامکمل 2 · اگلا S079 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
- S079 · `SKY-S079-r01` · دونوں طریقوں کا ایک محفوظ پروفائل، توقف سے تبدیلی، کام محفوظ، سفر اور واپسی پر منتخب طریقہ برقرار، آزاد سفر میں کہانی خود شروع نہیں ہوتی · 143/144 (99.31%) · نامکمل 1 · اگلا S080 · بلڈ اور ٹیسٹ نہیں چلائے گئے۔
