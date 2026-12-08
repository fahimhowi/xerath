# XERATH — ফোন থেকে Cloud Android Build (বাংলা)

এই Unity project-টি কম্পিউটার ছাড়াই cloud-এ Android APK বানানোর জন্য Unity Build Automation (UBA)-এ সেট করা যাবে। UBA হলো Unity-এর cloud build service। Build Automation-এ Android target আছে; Android build-এর জন্য Windows 11 24H2 builder সমর্থিত।

## Repository configuration

Unity Dashboard-এ Build Automation চালু করে GitHub source control যুক্ত করার পর:

| Setting | Value |
|---|---|
| Repository | `fahimhowi/xerath` |
| Branch | `game/rope-ninja-hero` |
| Project subfolder path | `game-unity` |
| Unity version | Auto detect (`2022.3.62f1`) |
| Target platform | Android |
| Builder OS | Windows 11 24H2 |
| Machine | Micro (free allowance থাকলে) |
| Build output | APK; AAB option OFF |
| Auto-build | প্রথমে OFF; manual build দিয়ে পরীক্ষা |
| Bundle ID | `com.fahimhowi.xerathgame` |

## Cloud scene generation

`Assets/Scenes/XerathCityPrototype.unity` source repository-তে আগে থেকে থাকা বাধ্যতামূলক নয়। Cloud build-এর আগে UBA-র Pre-Export Method-এ এই method name বসাতে হবে:

```
XerathCloudBuildPreprocessor.PreExport
```

এই method latest city scene generate করে, Build Settings-এ scene enable করে, এবং Android app name, package ID ও landscape orientation সেট করে।

## Dashboard setup — ফোনের browser দিয়েও করা যায়

1. Unity Dashboard-এ নিজের Unity account দিয়ে sign in করো: https://cloud.unity.com/
2. Development → Build Automation খুলে Get started চাপো।
3. Source control হিসেবে GitHub বেছে নিয়ে repository access authorize করো; শুধু প্রয়োজনীয় repository access দেবে।
4. Configuration → Quick target setup (অথবা Target setup) থেকে Android বেছে নাও।
5. উপরের Repository configuration table অনুযায়ী branch, project subfolder, Unity version ও Windows builder নির্বাচন করো।
6. Advanced Settings-এ Pre-Export Method হিসেবে `XerathCloudBuildPreprocessor.PreExport` বসাও।
7. Android settings-এ “Build app bundles (.aab) instead of an APK” বন্ধ রাখো।
8. Development/testing build-এর জন্য Credentials-এ “Auto-generated debug keystore” বেছে নাও, যদি এই option দেখায়। এটি Play Store release signing key নয়।
9. Save করে Build history থেকে একবার manual Build চালাও।
10. সফল হলে Build history-এর artifact থেকে APK download করে Android-এ install/test করো।

## Free allowance ও খরচ নিয়ন্ত্রণ

Unity-এর প্রকাশিত pricing table-এ Personal plan-এর জন্য মাসিক 200 Windows Micro minutes, 100 Linux Micro minutes এবং 100 Mac Standard minutes দেখানো আছে। Android-এর Windows builder হিসেবে Windows 11 24H2 সমর্থিত। Free allowance, account eligibility ও অবশিষ্ট usage Unity Dashboard-এর Manage organization → Usage allowance-এ দেখে নেবে।

Free allowance শেষ হলে build usage billable হতে পারে। তাই build চালানোর আগে usage allowance যাচাই করবে, budget/spend limit থাকলে enable করবে, এবং paid overage অনুমোদন না করে free allowance শেষ হলে build বন্ধ রাখবে। Card বা billing বাধ্যতামূলক কি না account ও region অনুযায়ী Dashboard-এ যাচাই করতে হবে; কোনো paid service স্বয়ংক্রিয়ভাবে চালু করবে না।

## Signing সতর্কতা

- Debug keystore দিয়ে test APK install করা যায়, কিন্তু এটি final release signing key নয়।
- পরবর্তী সময়ে release APK বানালে নিজস্ব release keystore নিরাপদে রাখতে হবে। Keystore/password কখনো chat বা public repository-তে দেবে না।
- এই project-এর package ID `com.fahimhowi.xerathgame`; ভবিষ্যতে package ID বদলালে একই app হিসেবে update ইনস্টল নাও হতে পারে।

## বর্তমান সীমাবদ্ধতা

- Cloud build configuration Dashboard-এ account owner-কে নিজে একবার তৈরি করতে হবে; GitHub repository file দিয়ে Unity Dashboard-এর source-control authorization বা billing settings স্বয়ংক্রিয়ভাবে করা যায় না।
- এই repository-তে Unity Editor চালিয়ে build test করা হয়নি। Pre-Export script source-এ যোগ করা হয়েছে, কিন্তু cloud build সফল হয়েছে—এমন দাবি করা হচ্ছে না।
- Unity Build Automation-এর free allowance বা account eligibility Dashboard-এ নিশ্চিত না হওয়া পর্যন্ত কোনো APK পাওয়া নিশ্চিত নয়।
