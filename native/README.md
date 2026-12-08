# Xerath Native Android — Firebase setup

This project keeps Xerath as its own Android app. Firebase is used only as its backend.

## Native Firebase features currently wired

- Firebase Authentication email/password sign-in and account creation.
- Email verification is required before cloud data access.
- Firestore chat history at `users/{uid}/nativeChats/{chatId}`.
- Local chat history remains on-device when offline or signed out.
- The existing Firebase project and named Firestore database are referenced; no new project is created.

## One-time Firebase Console setup

1. In the existing Xerath Firebase project, open Authentication → Sign-in method.
2. Enable **Email/Password**. Existing Google sign-in on the web app is not automatically exposed by this native email/password screen.
3. Open Firestore Database → Rules and merge the contents of `native/firestore-native-rules.txt` into the existing rules, inside `service cloud.firestore { match /databases/{database}/documents { ... } }`.
4. Publish the merged rules. Do not replace the existing rules with the snippet: preserve all existing app collections and permissions.

The new nested rule restricts chat reads and writes to the signed-in, email-verified owner. Until these rules are published, Firestore may reject native chat sync.

## Important limitations

- The native chat UI stores and syncs messages; it does **not** generate AI replies yet.
- Do not put a Gemini API key or other server secret in the APK. AI generation needs a separate trusted backend endpoint.
- App Check is not enforced yet because this Android package must first be registered/configured in the existing Firebase project and its attestation provider tested.
- The current CI build uses the repository's debug signing key for compatibility. That key is public in the source ZIP and is **not suitable for protecting production updates**. Before distributing broadly, create a private release keystore and store it in GitHub Actions Secrets; never commit it to this repository.
- R8 minification is enabled in the Android release build, but obfuscation is not a substitute for private signing or server-side authorization.

## Preserved source

The original `XERATH-GitHub-Ready.zip` remains in the repository unchanged. The GitHub Actions workflow applies native changes to an extracted build copy.
