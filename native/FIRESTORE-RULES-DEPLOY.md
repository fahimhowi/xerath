# Deploy Xerath Firestore rules

This workflow targets only the existing named Firestore database:

- Project: `gen-lang-client-0415434603`
- Database: `ai-studio-xerathkeyboard-0d597f04-8adc-419b-81c9-4fd54ed06dd2`

Before editing, the workflow fetches the **currently deployed rules from this exact database** through the Firebase Rules API. It then merges the native chat owner-only rule block into that live source and deploys only the named database. It does not deploy Hosting, indexes, Functions, or the default database. If the live rules cannot be fetched or are in an unexpected multi-file format, the workflow stops instead of guessing.

## One-time GitHub setup required

The workflow needs a Google service-account credential stored as a GitHub Actions secret. The credential must never be committed to the repository or pasted into a chat.

1. Ask the Firebase/Google Cloud project administrator to create or select a service account for CI deployment.
2. Grant it the **Firebase Rules Admin** role on project `gen-lang-client-0415434603`.
3. Create a JSON key for that service account and keep the downloaded file private.
4. In GitHub, open **fahimhowi/xerath → Settings → Secrets and variables → Actions → New repository secret**.
5. Name the secret exactly `FIREBASE_SERVICE_ACCOUNT`.
6. Paste the complete JSON key file contents into the secret value and save it. Never send the key to anyone or upload it to the repository.

## Run the deployment

1. Open **Actions** in the GitHub repository.
2. Select **Deploy Xerath Firestore Rules**.
3. Select **Run workflow** on branch `main`.

Wait for the workflow to finish. A successful Firebase CLI deployment confirms the rules were published. If it fails, share only the error text; never share the service-account JSON or private key.

## Safety

The workflow reads the current live rules first, merges only the native-chat rule block, and targets only the named Xerath database. Firebase CLI deployment replaces the ruleset on that target database with the merged source; the workflow deliberately avoids deploying to the default database.
