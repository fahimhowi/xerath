# XERATH — Unity Android Game

এই ফোল্ডারটি XERATH-এর আলাদা Unity game project। মূল অ্যাপের Firebase/native ফাইল এখানে পরিবর্তন করা হয় না।

## বর্তমান অবস্থা
- Unity 2022.3 LTS project structure
- প্রথম শহরের prototype scene তৈরির Editor builder
- Third-person player movement ও follow camera
- Rope grapple, jump, mobile touch buttons
- Starter car ও mission marker
- Offline player position/coin save
- FPS cap ও graphics quality manager

## প্রথম Scene তৈরি
Unity Editor-এ project খুলে:
1. Assets/Scenes folder তৈরি করুন (না থাকলে)।
2. Menu থেকে XERATH > Build First Playable City Scene চাপুন।
3. Assets/Scenes/XerathCityPrototype.unity খুলে Play চাপুন।

## Android build
Unity Editor থেকে Android Build Support, SDK/NDK এবং OpenJDK install করে Android platform-এ switch করতে হবে। APK build Unity Editor/Unity build runner ছাড়া সম্পন্ন হয় না। এই repository-তে থাকা পুরোনো native APK workflow Unity project build করে না; সেটি মূল main app source থেকে আলাদা কাজ করে।

## সতর্কতা
120 FPS একটি target cap মাত্র; ফোনের GPU, display refresh rate, heat ও scene complexity অনুযায়ী প্রকৃত FPS কম-বেশি হবে। প্রথম prototype-এ primitive placeholder assets আছে; পরবর্তী ধাপে proper 3D models, animations, interiors, missions, NPCs, vehicles ও world streaming যোগ হবে।
