package com.xerath.keyboard.ui

import android.annotation.SuppressLint
import android.graphics.Color
import android.os.Bundle
import android.view.View
import android.webkit.WebChromeClient
import android.webkit.WebResourceRequest
import android.webkit.WebView
import android.webkit.WebViewClient
import android.webkit.JavascriptInterface
import android.content.Intent
import com.google.android.gms.auth.api.signin.GoogleSignIn
import com.google.android.gms.auth.api.signin.GoogleSignInOptions
import com.google.android.gms.common.api.ApiException
import com.google.firebase.auth.GoogleAuthProvider
import androidx.activity.OnBackPressedCallback
import androidx.appcompat.app.AppCompatActivity
import androidx.webkit.WebViewAssetLoader

/**
 * Loads the complete Xerath frontend bundled inside this APK.
 * No AI Studio page or remote website is used as the app UI.
 * The system keyboard remains a separate native Android input method.
 */
class XerathWebActivity : AppCompatActivity() {
    private lateinit var webView: WebView
    private lateinit var assetLoader: WebViewAssetLoader
    private val googleSignInRequestCode = 7412

    @SuppressLint("SetJavaScriptEnabled")
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        XerathFirebase.initialize(applicationContext)
        title = "XERATH"
        window.statusBarColor = Color.rgb(7, 11, 20)
        window.navigationBarColor = Color.rgb(7, 11, 20)

        assetLoader = WebViewAssetLoader.Builder()
            .addPathHandler("/assets/", WebViewAssetLoader.AssetsPathHandler(this))
            .build()

        webView = WebView(this).apply {
            setBackgroundColor(Color.rgb(7, 11, 20))
            settings.javaScriptEnabled = true
            settings.domStorageEnabled = true
            settings.databaseEnabled = true
            settings.loadsImagesAutomatically = true
            settings.allowFileAccess = false
            settings.allowContentAccess = false
            settings.javaScriptCanOpenWindowsAutomatically = true
            settings.setSupportMultipleWindows(true)
            settings.mixedContentMode = android.webkit.WebSettings.MIXED_CONTENT_NEVER_ALLOW
            webChromeClient = WebChromeClient()
            addJavascriptInterface(object {
                @JavascriptInterface
                fun signInWithGoogle() {
                    runOnUiThread {
                        val options = GoogleSignInOptions.Builder(GoogleSignInOptions.DEFAULT_SIGN_IN)
                            .requestIdToken(getString(com.xerath.keyboard.R.string.default_web_client_id))
                            .requestEmail()
                            .build()
                        val client = GoogleSignIn.getClient(this@XerathWebActivity, options)
                        startActivityForResult(client.signInIntent, googleSignInRequestCode)
                    }
                }
            }, "XerathNativeAuth")
            webViewClient = object : WebViewClient() {
                override fun shouldInterceptRequest(
                    view: WebView?,
                    request: WebResourceRequest
                ): android.webkit.WebResourceResponse? {
                    return assetLoader.shouldInterceptRequest(request.url)
                        ?: super.shouldInterceptRequest(view, request)
                }

                override fun shouldOverrideUrlLoading(
                    view: WebView?,
                    request: WebResourceRequest
                ): Boolean {
                    val host = request.url.host.orEmpty()
                    return !(request.url.scheme == "http" && host == "127.0.0.1" && request.url.port == 3000)
                }
            }
        }

        setContentView(webView)
        webView.loadUrl("https://appassets.androidplatform.net/assets/xerath/index.html")

        onBackPressedDispatcher.addCallback(this, object : OnBackPressedCallback(true) {
            override fun handleOnBackPressed() {
                if (webView.canGoBack()) webView.goBack() else {
                    isEnabled = false
                    onBackPressedDispatcher.onBackPressed()
                }
            }
        })
    }

    @Deprecated("Deprecated in Android API; retained for Google sign-in activity result")
    override fun onActivityResult(requestCode: Int, resultCode: Int, data: Intent?) {
        super.onActivityResult(requestCode, resultCode, data)
        if (requestCode == googleSignInRequestCode) {
            val task = GoogleSignIn.getSignedInAccountFromIntent(data)
            try {
                val account = task.getResult(ApiException::class.java)
                val idToken = account.idToken ?: throw IllegalStateException("Google ID token missing")
                val credential = GoogleAuthProvider.getCredential(idToken, null)
                XerathFirebase.auth.signInWithCredential(credential)
                    .addOnSuccessListener { result ->
                        val user = result.user
                        val payload = org.json.JSONObject().apply {
                            put("ok", true)
                            put("uid", user?.uid ?: "")
                            put("email", user?.email ?: "")
                            put("displayName", user?.displayName ?: "")
                            put("idToken", idToken)
                        }
                        webView.evaluateJavascript("window.dispatchEvent(new CustomEvent('xerath-native-auth',{detail:$payload}))", null)
                    }
                    .addOnFailureListener { error -> sendAuthError(error.message ?: "Firebase sign-in failed") }
            } catch (error: Exception) {
                sendAuthError(error.message ?: "Google sign-in failed")
            }
        }
    }

    private fun sendAuthError(message: String) {
        val payload = org.json.JSONObject().apply { put("ok", false); put("error", message) }
        webView.evaluateJavascript("window.dispatchEvent(new CustomEvent('xerath-native-auth',{detail:$payload}))", null)
    }

    override fun onDestroy() {
        if (::webView.isInitialized) {
            webView.stopLoading()
            webView.loadUrl("about:blank")
            webView.removeAllViews()
            webView.destroy()
        }
        super.onDestroy()
    }
}
