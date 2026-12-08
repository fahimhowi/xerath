# XERATH: ROPE NINJA HERO — Unity Android Prototype

এটি XERATH repository-র আলাদা `game/rope-ninja-hero` branch-এ রাখা Unity prototype। মূল `main` branch পরিবর্তন করা হয়নি।

## লক্ষ্য
- Offline single-player 3D open-world prototype
- Third-person hero movement ও jump
- Rope grapple / tether
- Day-night cycle
- 30/45/60/90/120 FPS cap setting
- Mobile joystick ও touch buttons
- Local save (PlayerPrefs)

## Unity setup
Unity 2022.3 LTS বা পরবর্তী LTS দিয়ে 3D project তৈরি করে এই folder-এর `Assets` folder project-এ কপি করো। Android Build Support (SDK, NDK, OpenJDK) প্রয়োজন।

## Scene setup (প্রাথমিক)
1. Capsule-কে Player নাম দিয়ে Tag = Player সেট করো।
2. Player-এ Rigidbody ও CapsuleCollider যোগ করো; Rigidbody-তে Use Gravity চালু এবং Is Kinematic বন্ধ রাখো।
3. Player-এ HeroMotor ও RopeGrapple যোগ করো।
4. Main Camera-তে FollowCamera যোগ করে Target = Player দাও।
5. RopeGrapple-এ Main Camera ও LineRenderer assign করো।
6. City blocks/buildings-এ Collider থাকতে হবে।
7. Directional Light-এ DayNightCycle যোগ করে Sun assign করো।
8. UI joystick-এ TouchJoystick, Jump/Grapple buttons-এ MobileActionButton যুক্ত করো।
9. Settings UI থেকে GraphicsSettingsManager-এর FPS/quality methods কল করো।

## FPS note
120 FPS হলো target frame-rate cap; এটি বাস্তব 120 FPS নিশ্চিত করে না। Display refresh rate, GPU/CPU, thermal limits এবং scene load অনুযায়ী FPS নির্ভর করবে।

## Offline note
এই prototype gameplay scripts নেটওয়ার্ক ব্যবহার করে না। Local progress PlayerPrefs-এ থাকে। Login, cloud sync, ads ও multiplayer নেই।

## বর্তমান সীমাবদ্ধতা
এটি source prototype, finished game বা APK নয়। 3D art, character animations, vehicles, missions, sound, polished UI, optimization এবং device testing পরবর্তী কাজ।
