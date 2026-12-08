# XERATH — Android Playtest Checklist

এই checklist Unity Editor-এ project compile ও scene generate করার পর অনুসরণ করতে হবে। Source code repository-তে থাকা মানেই Unity-তে test সম্পন্ন হয়েছে—এমন নয়।

## A. Project ও scene
- [ ] Unity 2022.3.62f1-এ `game-unity` project খুলুন।
- [ ] Console-এর সব compile error ঠিক করুন; warning আলাদা করে নথিবদ্ধ করুন।
- [ ] `XERATH > Build First Playable City Scene` চালান।
- [ ] `Assets/Scenes/XerathCityPrototype.unity` খুলে Play দিন।

## B. World / environment
- [ ] চারদিকের পাহাড়, snow-cap, coastline, river, bridge ও রাস্তা দৃশ্যমান কি না দেখুন।
- [ ] পাহাড়ের collider-এ player আটকে যায় কি না এবং পাহাড়ের মধ্যে camera clip করে কি না দেখুন।
- [ ] Day/night বদলালে street lights সঠিক সময়ে জ্বলে/নিভে কি না দেখুন।
- [ ] Clear, cloudy ও rain cycle এবং rain particle যাচাই করুন।

## C. Traffic / NPC
- [ ] Downtown signal-এর green → yellow → red phase পরীক্ষা করুন।
- [ ] Horizontal/vertical traffic একসঙ্গে green হয় না নিশ্চিত করুন।
- [ ] Red/yellow phase-এ traffic stop line-এর আগে থামে কি না দেখুন।
- [ ] Junction-এ আগে থেকেই থাকা গাড়ি আটকে না থেকে junction clear করে কি না দেখুন।
- [ ] Zebra crossing pedestrian সঠিকভাবে রাস্তা পার হয় কি না দেখুন।
- [ ] পার হওয়া শুরু করার পর signal বদলালেও pedestrian রাস্তার মাঝখানে আটকে না থেকে অপর পাশে পৌঁছায় কি না দেখুন।
- [ ] Horizontal traffic red থাকলে pedestrian crossing শুরু/চালিয়ে যায় এবং horizontal green হলে অপেক্ষা করে কি না দেখুন।
- [ ] Traffic wrap-around, wheel rotation, weather speed এবং pedestrian night/rain behaviour পরীক্ষা করুন।

## D. Gameplay
- [ ] Player movement, jump, camera, rope grapple ও collision।
- [ ] Keyboard input ছেড়ে দিলে player movement থামে কি না দেখুন।
- [ ] Camera reference না থাকলে player controller error ছাড়া থামে কি না দেখুন।
- [ ] গাড়িতে ওঠা/নামা, steering, brake এবং camera target।
- [ ] নৌকায় ওঠা/নামা, steering ও water animation।
- [ ] Aircraft arcade boarding/exit ও controls।
- [ ] Rafi mission, airport check-in, river delivery, shop, house, hunger/energy, wanted response।
- [ ] Minimap/full map, coins, save/load এবং pause/quit persistence।

## E. Android device test
- [ ] Android Build Support, SDK/NDK ও OpenJDK configure করুন।
- [ ] Development APK build করে Redmi Note 13-এ install করুন।
- [ ] Touch controls, aspect ratio, UI overlap, app pause/resume ও offline save পরীক্ষা করুন।
- [ ] 30/45/60 FPS cap-এ frame pacing, heat ও battery use পর্যবেক্ষণ করুন।
- [ ] 90/120 FPS option কেবল device/display stable থাকলে পরীক্ষা করুন; target cap মানেই প্রকৃত FPS নয়।
- [ ] Crash, missing material, pink shader, missing input ও performance issue নথিবদ্ধ করে fix করুন।

## বর্তমান অবস্থা
এই মুহূর্তে GitHub source update ও static inspection করা হচ্ছে। Unity Editor চালিয়ে compile, Play Mode বা Android APK test করার কোনো verified result এখনো নেই।
