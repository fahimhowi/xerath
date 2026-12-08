# Deploy Xerath Firestore rules

This workflow deploys rules only to the existing named Firestore database:

- Project: `gen-lang-client-0415434603`
- Database: `ai-studio-xerathkeyboard-0d597f04-8adc-419b-81c9-4fd54ed06dd2`

It downloads the original Xerath source archive, keeps the existing `firestore.rules`, merges the native chat owner-only rule block, writes a separate named-database rules file, and deploys only that database's rules. It does not deploy Hosting, indexes, Functions, or the default database.

## One-time GitHub setup required

The repository workflow needs a Google service-account credential stored as a GitHub Actions secret. The credential must never be committed to the repository or pasted into a chat.

1. Have the Firebase/Google Cloud project administrator create or select a service account for CI deployment.
2. Grant it the **Firebase Rules Admin** role on project `gen-lang-client-0415434603`.
3. Create a JSON key for that service account and keep the downloaded file private.
4. In GitHub, open **fahimhowi/xerath → Settings → Secrets and variables → Actions → New repository secret**.
5. Name the secret exactly `FIREBASE_SERVICE_ACCOUNT`.
6. Paste the complete JSON key file contents into the secret value and save it. Do not send the key to anyone or upload it to the repository.

## Run the deployment

1. Open **Actions** in the GitHub repository.
2. Select **Deploy Xerath Firestore Rules**.
3. Select **Run workflow** on branch `main`.

The job log must end with a successful Firebase deployment message. If it fails, share only the error text; never share the service-account JSON or any private key.

## Safety

The workflow targets only the named Xerath database and uses a separate rules source file for it. The CLI deploy replaces the current rules on that target database with the merged source. Review the merged rules artifact/log before running if the live database has rules that were edited outside the original project archive.
